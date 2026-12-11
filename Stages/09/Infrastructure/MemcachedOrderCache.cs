using System.Globalization;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PizzaOrders.Application;

namespace PizzaOrders.Infrastructure;

public sealed class MemcachedOrderCache(IConfiguration config, ILogger<MemcachedOrderCache> logger) : IOrderCache
{
    private readonly string host = config["Memcached:Host"] ?? "127.0.0.1";
    private readonly int port = config.GetValue("Memcached:Port", 11211);
    private static string Key(Guid id) => $"pizza-orders:v1:{id:N}";

    public Task<OrderDto?> GetAsync(Guid id, CancellationToken ct) =>
        ExecuteAsync<OrderDto?>(async (stream, token) =>
        {
            await SendAsync(stream, $"get {Key(id)}\r\n", token);
            var header = await ReadLineAsync(stream, token);
            if (header == "END") return null;
            var parts = header.Split(' ');
            if (parts.Length != 4 || parts[0] != "VALUE" || parts[1] != Key(id) ||
                !int.TryParse(parts[3], NumberStyles.None, CultureInfo.InvariantCulture, out var length) ||
                length is < 1 or > 65536)
                throw new IOException("Invalid Memcached value header.");

            var payload = new byte[length];
            await stream.ReadExactlyAsync(payload, token);
            if (await ReadLineAsync(stream, token) != "" || await ReadLineAsync(stream, token) != "END")
                throw new IOException("Invalid Memcached response terminator.");

            logger.LogInformation("Memcached hit for order {OrderId}", id);
            return JsonSerializer.Deserialize<OrderDto>(payload);
        }, ct);

    public Task SetAsync(OrderDto order, CancellationToken ct) =>
        ExecuteAsync(async (stream, token) =>
        {
            var payload = JsonSerializer.SerializeToUtf8Bytes(order);
            await SendAsync(stream, $"set {Key(order.Id)} 0 30 {payload.Length}\r\n", token);
            await stream.WriteAsync(payload, token);
            await SendAsync(stream, "\r\n", token);
            if (await ReadLineAsync(stream, token) != "STORED")
                throw new IOException("Memcached did not store the value.");
            return true;
        }, ct);

    public Task RemoveAsync(Guid id, CancellationToken ct) =>
        ExecuteAsync(async (stream, token) =>
        {
            await SendAsync(stream, $"delete {Key(id)}\r\n", token);
            if (await ReadLineAsync(stream, token) is not ("DELETED" or "NOT_FOUND"))
                throw new IOException("Memcached did not invalidate the value.");
            return true;
        }, ct);

    private async Task<T?> ExecuteAsync<T>(Func<NetworkStream, CancellationToken, Task<T>> operation, CancellationToken ct)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(TimeSpan.FromMilliseconds(350));
        using var client = new TcpClient();
        try
        {
            await client.ConnectAsync(host, port, timeout.Token);
            return await operation(client.GetStream(), timeout.Token);
        }
        catch (Exception ex) when (ex is SocketException or IOException or JsonException ||
                                   ex is OperationCanceledException && !ct.IsCancellationRequested)
        {
            logger.LogDebug(ex, "Memcached operation failed");
            return default;
        }
    }

    private static ValueTask SendAsync(NetworkStream stream, string command, CancellationToken ct) =>
        stream.WriteAsync(Encoding.ASCII.GetBytes(command), ct);

    private static async Task<string> ReadLineAsync(NetworkStream stream, CancellationToken ct)
    {
        var bytes = new List<byte>();
        var buffer = new byte[1];
        while (bytes.Count < 512)
        {
            await stream.ReadExactlyAsync(buffer, ct);
            if (buffer[0] == '\n' && bytes.Count > 0 && bytes[^1] == '\r')
                return Encoding.ASCII.GetString(bytes.ToArray(), 0, bytes.Count - 1);
            bytes.Add(buffer[0]);
        }

        throw new IOException("Memcached response line is too long.");
    }
}
