# PizzaOrders API

���砫쭨� ���� ASP.NET Core 8 ��� �ࠪ�筨� ஡?� �1-9. ����� `Stages/01`-`Stages/09` �?����� ���?����? ����?� ������ API. �?���쭠 ����?� ஧�?饭� � `Stages/09`. � ����?� ����? ����� �?���� `Web/Web.csproj` � Visual Studio ��� ��� ����� � VS Code.

| ����� | ��?�� |
|---|---|
| 01 | Domain, Application, Infrastructure, Web ? ���⥪�� ��������� |
| 02 | ���?� `OrderCreated` ? ��ୠ� ���? |
| 03 | ����?����� �㤨�� � �થ����?�, ����ࠪ�?� �客�� |
| 04 | �������?� ? �� ����� ��������⥩ � DI |
| 05 | SQLite, EF Core, Repository � Unit of Work |
| 06 | ������� �����, DTO �?����?�? � ���?�� |
| 07 | ����?� ���?⥪��� � ��?�? �7, ��� �?����?��� ����?� �6 |
| 08 | FluentValidation ? ������஢���� ����� 400 |
| 09 | Cache-aside �१ Memcached � ?����?���?�� �?�� �?�⢥द���� |

## �����

����?��� .NET SDK 8. ��� �5-9 �?� �� ����� ��?ન ����?��� ����� �� �����?� NuGet. ��� �業��?� � ��襬 �9 ������?�� Docker Desktop ? �������� � ��७� ஧���������� ���?��:

```powershell
docker compose -f Stages/09/Web/compose.yaml up -d
dotnet run --project Stages/09/Web -- --urls http://localhost:5080
```

��� ������ ?�讣� �⠯� ���?�?�� `09` ����஬ �⠯� � ������? `dotnet run`. SQLite �⢮��� 䠩� `pizza-orders.db` � ஡��?� ����? �����. �� ���ॡ� ������ ��६�� ��� �१ ��?��� `ConnectionStrings__Orders` �? ���祭�� `Data Source=C:/���/pizza-orders.db`. ��� Memcached ���������, �⠯ �9 ���㣮��� �⠭�� �१ SQLite.

## ��ॢ?ઠ � PowerShell

�?�� ������ API �?��਩� ��㣥 �?��� PowerShell:

```powershell
$api = 'http://localhost:5080'
Invoke-RestMethod "$api/menu"

$order = Invoke-RestMethod "$api/orders" -Method Post -ContentType 'application/json' -Body '{"pizza":"Pepperoni","quantity":2}'
$order
$url = "$api/orders/$($order.id)"
Invoke-RestMethod $url
Invoke-RestMethod $url
Invoke-RestMethod "$url/confirm" -Method Post
Invoke-RestMethod $url
```

�⢮७�� ��� HTTP 201. �⠯� �1-5 ��������� �᫮��� �����, �⠯� �6-9 ��������� `Pending` ��� `Confirmed`. ?� �2 � ���᮫? ����� ����� `Kitchen demo`, � � �3 � � `Audit`. ?� �5 �����?�� �⠭�� �?�� ��१����� �� ⮬� ᠬ��� 䠩�? SQLite.

��� �8-9 ���?�?�� `{"pizza":"Unknown","quantity":0}`. ��?������� HTTP 400, � � ��'��? `errors` ����� ��� ���� `Pizza` � `Quantity`.

��� �9 ?� ����饭�� Memcached ��㣥 �⠭�� ���?�� ���� 30 ᥪ㭤 ������� `Memcached hit` � ���᮫?. �?�� �?�⢥द���� ����㯭� �⠭�� ��� ������� `Confirmed`. �������� `docker compose -f Stages/09/Web/compose.yaml stop` ? �����?�� GET, 鮡 ��ॢ?�� �⠭�� � SQLite.

## �?��?� ? ���������

`OrderCreated` ��஡������� � ������ ����?. ��஡���� ������ ��ୠ� ? ������������ ॠ��?� ���?. � �9 TTL �⠭����� 30 ᥪ㭤. �?�� ��?�� ������ ���� �����������. ���� �⠭�� ? �?�⢥द���� ����� ��ࠫ��쭮, ��� ���祭�� ���� ��� ����୮ ����ᠭ� � ��� �� �����襭�� TTL.

�⠯� �1-7 �?�࠭� �� .NET 8. ����� FluentValidation 11.11.0 ��� �8-9 ����?��� � NuGet. Docker Engine � �।����? ��ॢ?ન �� ������㯭��.

- [���㬥���?� FluentValidation](https://docs.fluentvalidation.net/en/latest/aspnet.html)
- [����⮢�� ��⮪�� Memcached](https://docs.memcached.org/protocols/basic/)

