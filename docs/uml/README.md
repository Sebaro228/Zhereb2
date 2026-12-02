# UML-діаграми для бізнес-задачі «Вакцинація»

Проєкт: **Zhereb2** — ветеринарна клініка, ASP.NET Core Web API + MongoDB.
Бізнес-задача: **вакцинація тварини** (`PATCH /api/MedicalCard/Vaccinate/{id}`).

## Файли

| Файл | Що це |
|---|---|
| `component-diagram.puml` / `.png` | UML Component Diagram усієї архітектури |
| `sequence-vaccination.puml` / `.png` | UML Sequence Diagram для фактичного ендпоінта `Vaccinate` |
| `sequence-vaccination-appointment.puml` / `.png` | Додаткова діаграма: створення запису на вакцинацію з `CreateMedicalCardEntryDto` |

## Компонентна діаграма

Показано шари:

- **Client** — Swagger UI / frontend;
- **Controllers** — `AuthController`, `PetController`, `VeterinarianController`, `MedicalCardController`;
- **інтерфейси сервісів** — `IAuthService`, `IPetService`, `IVetService`, `IEntryService`, `IJwtService`;
- **Services** — `AuthService`, `PetService`, `VetService`, `EntryService`, `JwtService`;
- **інтерфейс репозиторіїв** — `IRepository<Document, Model>`;
- **Repositories** — `Repository<Document, Model>`, `EntryRepository`, `PetRepository`, `VetRepository`, `RefreshTokenRepository`;
- **MongoDbContext** — отримує `IMongoCollection<T>` у драйвера;
- **MongoDB Driver** (`MongoDB.Driver`);
- **MongoDB** (база `PetDB`).

Напрямки залежностей:

- `Client → Controllers` — HTTPS + JWT;
- `Controllers ⇢ інтерфейси сервісів` — **required** (пунктирна стрілка);
- `Services ⇢ інтерфейси сервісів` — **provided** (пунктирна стрілка з порожнім трикутником);
- `Services ⇢ IRepository` — required;
- `Repository<T> ⇢ IRepository` — provided;
- `Repositories → MongoDbContext → MongoDB Driver → MongoDB`.

Червоним виділено бізнес-задачу «Вакцинація»: `MedicalCardController`, `IEntryService`, `EntryService`, `EntryRepository`, `PetRepository`.

## Sequence-діаграма вакцинації

`sequence-vaccination.puml` відображає реальний код `MedicalCardController.Vaccinate`:

1. клієнт надсилає `PATCH /api/MedicalCard/Vaccinate/{id}` з JWT;
2. контролер перевіряє роль `Admin` і викликає `IEntryService.VaccinateAsync(id)`;
3. сервіс через `EntryRepository` дістає запис медкартки з MongoDB;
4. перевіряє час прийому (30 хвилин) і статус (`Paid`/`Completed`);
5. через `PetRepository` оновлює `Pet.VaccinStatus = UpToDate`;
6. через `EntryRepository` ставить `Status = Completed` і `RevaccinationDate = +1 рік`;
7. повертає `200 OK` або `400 Bad Request`.

> **Важливо про DTO.** У цьому ендпоінті тіла запиту немає: `id` передається як route-параметр. Тому в основній діаграмі DTO не показаний, але додано примітку. Пункт завдання «запит клієнта та DTO» повністю закриває друга діаграма `sequence-vaccination-appointment.puml`: там контролер приймає `CreateMedicalCardEntryDto` (`AppointmentTime`, `PetId`, `VeterinarianId`) у `POST /api/MedicalCard/AddMedicalCard`, а сервіс звертається до трьох репозиторіїв (`VetRepository`, `PetRepository`, `EntryRepository`) і MongoDB.

## Як згенерувати PNG

```powershell
# Sequence-діаграми (Graphviz не потрібен)
java -jar plantuml.jar -charset UTF-8 -tpng sequence-vaccination.puml
java -jar plantuml.jar -charset UTF-8 -tpng sequence-vaccination-appointment.puml

# Компонентна діаграма (потрібен Graphviz / dot)
java -jar plantuml.jar -charset UTF-8 -graphvizdot "C:\Program Files\Graphviz\bin\dot.exe" -tpng component-diagram.puml
```

Якщо PlantUML не знаходить Graphviz, можна додати `!pragma layout smetana` на початок
`component-diagram.puml`, але з Graphviz компонування виходить охайнішим.

## Відповідність коду

| Елемент діаграми | Файл у проєкті |
|---|---|
| `MedicalCardController` | `Zhereb2/Controllers/MedicalCardController.cs` |
| `IEntryService` | `BLL/Interfaces/IEntryService.cs` |
| `EntryService` | `BLL/Services/EntryService.cs` |
| `IRepository<Document, Model>` | `DLL/Interfaces/IRepository.cs` |
| `Repository<Document, Model>` | `DLL/Repositories/Repository.cs` |
| `EntryRepository` | `DLL/Repositories/EntryRepository.cs` |
| `PetRepository` | `DLL/Repositories/PetRepository.cs` |
| `VetRepository` | `DLL/Repositories/VetRepository.cs` |
| `MongoDbContext` | `DLL/Context/MongoDbContext.cs` |
| `CreateMedicalCardEntryDto` | `BLL/DTOs/CreateMedicalCardEntryDto.cs` |
