# PizzaOrders API

Навчальний проєкт ASP.NET Core 8 для практичних робіт №1–9. Папки `Stages/01`–`Stages/09` містять послідовні версії одного API. Фінальна версія розміщена в `Stages/09`. У кожній папці можна відкрити `Web/Web.csproj` у Visual Studio або всю папку у VS Code.

| Робота | Зміна |
|---|---|
| 01 | Domain, Application, Infrastructure, Web і контекст замовлень |
| 02 | Подія `OrderCreated` і журнал кухні |
| 03 | Розділення аудиту та оркестрації, абстракція сховища |
| 04 | Реєстрації і час життя залежностей у DI |
| 05 | SQLite, EF Core, Repository та Unit of Work |
| 06 | Команда вводу, DTO відповіді та мапінг |
| 07 | Аналіз архітектури у звіті №7, код відповідає версії №6 |
| 08 | FluentValidation і структурований статус 400 |
| 09 | Cache-aside через Memcached з інвалідацією після підтвердження |

## Запуск

Потрібен .NET SDK 8. Для №5–9 під час першої збірки потрібен доступ до пакетів NuGet. Для сценарію з кешем №9 запустіть Docker Desktop і виконайте з кореня розпакованого архіву:

```powershell
docker compose -f Stages/09/Web/compose.yaml up -d
dotnet run --project Stages/09/Web -- --urls http://localhost:5080
```

Для запуску іншого етапу замініть `09` номером етапу у команді `dotnet run`. SQLite створює файл `pizza-orders.db` у робочій папці процесу. За потреби задайте окремий шлях через змінну `ConnectionStrings__Orders` зі значенням `Data Source=C:/шлях/pizza-orders.db`. Якщо Memcached вимкнений, етап №9 обслуговує читання через SQLite.

## Перевірка в PowerShell

Після запуску API відкрийте друге вікно PowerShell:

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

Створення дає HTTP 201. Етапи №1–5 повертають числовий статус, етапи №6–9 повертають `Pending` або `Confirmed`. Із №2 у консолі можна знайти `Kitchen demo`, а з №3 ще й `Audit`. Із №5 повторіть читання після перезапуску на тому самому файлі SQLite.

Для №8–9 надішліть `{"pizza":"Unknown","quantity":0}`. Очікується HTTP 400, а в об’єкті `errors` мають бути поля `Pizza` та `Quantity`.

Для №9 із запущеним Memcached друге читання поспіль протягом 30 секунд показує `Memcached hit` у консолі. Після підтвердження наступне читання має повернути `Confirmed`. Виконайте `docker compose -f Stages/09/Web/compose.yaml stop` і повторіть GET, щоб перевірити читання з SQLite.

## Підхід і обмеження

`OrderCreated` обробляється в одному процесі. Обробники ведуть журнал і демонструють реакцію кухні. У №9 TTL становить 30 секунд. Після зміни статусу ключ видаляється. Поки читання і підтвердження йдуть паралельно, старе значення може бути повторно записане в кеш до завершення TTL.

Етапи №1–7 зібрано на .NET 8. Пакет FluentValidation 11.11.0 для №8–9 потрібен з NuGet. Docker Engine у середовищі перевірки був недоступний.

- [Документація FluentValidation](https://docs.fluentvalidation.net/en/latest/aspnet.html)
- [Текстовий протокол Memcached](https://docs.memcached.org/protocols/basic/)

