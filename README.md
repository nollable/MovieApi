# MovieApi

Ett REST-API för filmer, skådespelare, recensioner och statistik, byggt med **ASP.NET Core Web API** och **Entity Framework Core**.

Projektet är en övning i .NET-utbildningen. Det byggdes först som en monolit (Övning 3) och har sedan delats upp i flera lager enligt clean architecture (Övning 5).

## Teknik

| | |
|---|---|
| Ramverk | .NET 10, ASP.NET Core Web API (controllers) |
| ORM | Entity Framework Core 10 |
| Mappning | AutoMapper 14 |
| Databas | SQL Server LocalDB |
| Dokumentation | OpenAPI |
| Testning | Postman |
| Diagram | EF Core Power Tools |

## Kom igång

### Krav

- .NET 10 SDK
- Visual Studio 2026 (eller annan IDE) med SQL Server LocalDB

### Starta projektet

1. Klona repot
   ```bash
   git clone https://github.com/irlmonster/MovieApi.git
   ```
2. Öppna `MovieApi.slnx` i Visual Studio
3. Skapa databasen. Migrationerna ligger i `MovieApi.Data`, medan `MovieApi` är startprojektet.

   I **Package Manager Console**, med *Default project* satt till `MovieApi.Data`:
   ```
   Update-Database
   ```
   Eller med .NET CLI:
   ```bash
   dotnet ef database update --project MovieApi.Data --startup-project MovieApi
   ```
4. Starta med `F5`

När appen startar i Development-läge fylls databasen automatiskt med testdata (13 filmer från fyra länder, med regissörer, skådespelare, roller, genrer och recensioner).

Seedingen sker i två steg:

1. **Grundgenrer** (Action, Sci-Fi, Drama, Comedy och Documentary) kontrolleras vid varje start. De som saknas läggs till, de som redan finns lämnas orörda. På så sätt kommer nya grundgenrer in även i en databas som redan har data.
2. **Övrig testdata** (filmer, regissörer, skådespelare, länder och recensioner) läggs bara in om databasen saknar filmer.

Connection string finns i `appsettings.json` under `ConnectionStrings:MovieContext`.

### Börja om från början

```
Drop-Database
Update-Database
```

Starta sedan appen igen så seedas databasen på nytt.

## Datamodell

```mermaid
erDiagram
    MOVIE ||--o| MOVIEDETAILS : "har"
    MOVIE ||--o{ REVIEW : "har"
    MOVIE ||--o{ MOVIEACTOR : "har"
    ACTOR ||--o{ MOVIEACTOR : "medverkar i"
    MOVIE }o--o{ GENRE : "MovieGenre"
    DIRECTOR ||--o{ MOVIE : "regisserar"
    COUNTRY ||--o{ MOVIE : "producerar"

    MOVIE {
        int Id PK
        string Title
        int Year
        int Duration
        int DirectorId FK
        int CountryId FK
    }
    MOVIEDETAILS {
        int Id PK
        string Synopsis
        string Language
        decimal Budget
        int MovieId FK
    }
    REVIEW {
        int Id PK
        string ReviewerName
        string Comment
        int Rating
        int MovieId FK
    }
    ACTOR {
        int Id PK
        string Name
        int BirthYear
    }
    MOVIEACTOR {
        int MovieId PK, FK
        int ActorId PK, FK
        string Role
    }
    GENRE {
        int Id PK
        string Name
    }
    DIRECTOR {
        int Id PK
        string Name
    }
    COUNTRY {
        int Id PK
        string Name
    }
```

| Relation | Typ | Kommentar |
|---|---|---|
| Movie ↔ MovieDetails | 1:1 | Unikt index på `MovieId` |
| Movie → Review | 1:M | Recensioner tas bort med filmen |
| Movie ↔ Actor | N:M | Via `MovieActor`, egen entitet med `Role` och sammansatt nyckel |
| Movie ↔ Genre | N:M | Via kopplingstabellen `MovieGenre` |
| Movie → Director | M:1 | `Restrict`: en regissör med filmer kan inte tas bort |
| Movie → Country | M:1 | `Restrict`: ett land med filmer kan inte tas bort |

All konfiguration görs med **Fluent API** i separata klasser under `MovieApi.Data/Configurations` (`IEntityTypeConfiguration<T>`), så att modellklasserna hålls fria från databasattribut.

### DbContext-diagram

Diagrammet nedan är genererat från `MovieContext` med **EF Core Power Tools** (Add DbContext Diagram). Källfilen ligger i `MovieApi/MovieContext.dgml` och kan öppnas i Visual Studio med DGML-editorn.

![DbContext-diagram](docs/dbcontext-diagram.png)

## Endpoints

### Movies

| Metod | Route | Beskrivning |
|---|---|---|
| GET | `/api/movies` | Alla filmer |
| GET | `/api/movies/{id}` | En film |
| GET | `/api/movies/{id}/details` | En film med detaljer, recensioner och skådespelare med roller |
| POST | `/api/movies` | Skapa film (inklusive MovieDetails) |
| PUT | `/api/movies/{id}` | Uppdatera hela filmen |
| PATCH | `/api/movies/{id}` | Uppdatera enskilda fält i Movie och MovieDetails (JSON Patch) |
| DELETE | `/api/movies/{id}` | Ta bort film |

**Filtrering** på `GET /api/movies` med query-parametrar, som kan kombineras:

```
GET /api/movies?genre=Drama
GET /api/movies?year=1994
GET /api/movies?actor=Tom+Hanks
GET /api/movies?genre=Drama&year=1998
```

### Paginering

Listorna `GET /api/movies`, `GET /api/actors` och `GET /api/movies/{movieId}/reviews` delas upp i sidor med `page` och `pageSize`. Det går att kombinera med filtren ovan.

```
GET /api/movies?page=2&pageSize=5
GET /api/movies?genre=Drama&page=1&pageSize=3
```

| Parameter | Standard | Regel |
|---|---|---|
| page | 1 | Värden under 1 blir 1 |
| pageSize | 10 | Max 100. Värden under 1 blir 10 |

Svaret innehåller sidans poster i `items` och information om sidorna i `metadata`:

```json
{
  "items": [ ... ],
  "metadata": {
    "totalItems": 13,
    "currentPage": 2,
    "totalPages": 3,
    "pageSize": 5
  }
}
```

### Actors

| Metod | Route | Beskrivning |
|---|---|---|
| GET | `/api/actors` | Alla skådespelare |
| GET | `/api/actors/{id}` | En skådespelare |
| POST | `/api/actors` | Skapa skådespelare |
| PUT | `/api/actors/{id}` | Uppdatera skådespelare |
| POST | `/api/movies/{movieId}/actors` | Lägg till skådespelare i film, med roll |

### Reviews

| Metod | Route | Beskrivning |
|---|---|---|
| GET | `/api/movies/{movieId}/reviews` | Recensioner för en film |
| POST | `/api/movies/{movieId}/reviews` | Skriv recension |
| DELETE | `/api/reviews/{id}` | Ta bort recension |

### Reports

| Metod | Route | Beskrivning |
|---|---|---|
| GET | `/api/reports/genres/popular` | Genrer sorterade efter antal filmer |
| GET | `/api/reports/movies/with-most-reviews` | Filmen med flest recensioner |
| GET | `/api/reports/movies/longest-per-country` | Längsta filmen i varje land |
| GET | `/api/reports/actors/most-active` | Topp 5 skådespelare efter antal filmer |
| GET | `/api/reports/movies/average-ratings` | Snittbetyg och antal recensioner per genre |
| GET | `/api/reports/movies/top5pergenre` | De fem bäst betygsatta filmerna i varje genre |

## Exempel

Id:n för genrer, regissörer och länder beror på i vilken ordning de seedades. Kontrollera dem i databasen om exemplen ger 400.

### Skapa en film

`POST /api/movies`

```json
{
  "title": "Back to the Future",
  "year": 1985,
  "duration": 116,
  "genreIds": [2, 4],
  "directorId": 2,
  "countryId": 1,
  "synopsis": "A teenager accidentally travels back in time in a DeLorean.",
  "language": "English",
  "budget": 19000000
}
```

### Uppdatera enskilda fält (PATCH)

`PATCH /api/movies/1` med `Content-Type: application/json-patch+json`

```json
[
  { "op": "replace", "path": "/title", "value": "The Matrix Reloaded" },
  { "op": "replace", "path": "/budget", "value": 150000000 }
]
```

Fält som kan patchas: `title`, `year`, `duration`, `synopsis`, `language` och `budget`. Fälten från Movie och MovieDetails ligger i samma platta `MoviePatchDto`, så båda kan ändras i ett anrop. Genrer, regissör och land ändras med PUT.

### Lägg till skådespelare i film

`POST /api/movies/1/actors`

```json
{
  "actorId": 3,
  "role": "Agent Smith"
}
```

### Skriv en recension

`POST /api/movies/1/reviews`

```json
{
  "reviewerName": "Mats",
  "comment": "En klassiker.",
  "rating": 5
}
```

## Validering och statuskoder

Alla controllers har `[ApiController]`, vilket ger automatisk validering av DTOs. Bryter en request mot reglerna nedan returneras **400 Bad Request** innan controllern körs.

| Fält | Regel |
|---|---|
| Title | Obligatorisk, max 100 tecken |
| Year | 1888 till 2100 |
| Duration | 1 till 800 minuter |
| GenreIds | Minst en genre |
| DirectorId, CountryId, ActorId | Minst 1 |
| Rating | 1 till 5 |
| Role | Obligatorisk, max 100 tecken |

| Kod | När |
|---|---|
| 200 OK | Lyckad hämtning |
| 201 Created | Resurs skapad (med `Location`-header) |
| 204 No Content | Lyckad uppdatering, borttagning eller koppling |
| 400 Bad Request | Valideringsfel, eller genre/regissör/land som inte finns (returneras som ProblemDetails) |
| 404 Not Found | Film, skådespelare eller recension med angivet Id finns inte |
| 409 Conflict | Skådespelaren är redan kopplad till filmen, eller titeln finns redan |
| 422 Unprocessable Entity | Förfrågan bryter mot en affärsregel (se nedan) |

### Felsvar med ProblemDetails

Fel returneras i formatet **ProblemDetails** (RFC 9457), så att klienten alltid får samma struktur och kan läsa ut vad som gick fel.

Skapas en film med en genre som inte finns berättar svaret exakt vilket id som saknas:

`POST /api/movies` med `"genreIds": [1, 99]`

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "Filmen kunde inte skapas",
  "status": 400,
  "detail": "Genre med id 99 finns inte."
}
```

Samma sak gäller regissör och land. Valideringsfel från DTO:erna (till exempel en tom `genreIds`) returneras automatiskt som **ValidationProblemDetails** tack vare `[ApiController]`, med ett `errors`-fält per ogiltigt fält.

## Affärsregler

Reglerna kontrolleras i servicelagret. Gränsvärdena finns samlade i `MovieApi.Services/BusinessRules.cs`.

| # | Regel | Var | Svar |
|---|---|---|---|
| 1 | En film får max ha 10 recensioner | `ReviewService.CreateAsync` | 422 |
| 2 | En skådespelare kan inte läggas till i samma film två gånger | `ActorService.AddToMovieAsync` | 409 |
| 3 | Budget får inte vara negativ | Validering i DTO (`[Range(0, ...)]`) | 400 |
| 4 | En film som är äldre än 20 år får max ha 5 recensioner | `ReviewService.CreateAsync`, och i `MovieService` när året ändras | 422 |
| 5 | En dokumentär får max ha 10 skådespelare och en budget på högst 1 000 000 | `MovieService` (budget vid create, PUT och PATCH, och antal skådespelare vid ändring till dokumentär) och `ActorService.AddToMovieAsync` | 422 |
| 6 | Två filmer får inte ha samma titel | `MovieService` vid create, PUT och PATCH | 409 |

En film räknas som dokumentär om en av dess genrer är *Documentary*. Eftersom en film kan ha flera genrer gäller dokumentärreglerna även för till exempel en film som är både *Documentary* och *Drama*.

## Arkitektur

Lösningen är uppdelad i sex projekt. Varje lager har ett eget ansvar och känner bara till lagren under sig.

```mermaid
flowchart TD
    API[MovieApi<br/>startprojekt] --> Presentation[MovieApi.Presentation]
    API --> Services[MovieApi.Services]
    API --> Data[MovieApi.Data]
    Presentation --> Contracts[MovieApi.Service.Contracts]
    Services --> Contracts
    Contracts --> Core[MovieApi.Core]
    Data --> Core
```

| Projekt | Ansvar |
|---|---|
| **MovieApi** | Startprojekt. `Program.cs`, konfiguration och registrering i DI. Kopplar ihop alla lager |
| **MovieApi.Presentation** | Controllers. Tar emot HTTP-anrop, anropar servicelagret och översätter svaret till statuskoder. Ingen logik och ingen databasåtkomst |
| **MovieApi.Service.Contracts** | Interface för servicelagret (`IServiceManager`, `IMovieService` med flera) |
| **MovieApi.Services** | Affärslogik. Kontrollerar att genrer, regissörer och länder finns, mappar mellan entiteter och DTOs och sparar via Unit of Work |
| **MovieApi.Core** | Entiteter, DTOs och interface för repositories och Unit of Work. Beror inte på något annat projekt |
| **MovieApi.Data** | `MovieContext`, Fluent API-konfiguration, migrationer, repositories, Unit of Work, AutoMapper-profil och seeding |

Ett anrop går genom lagren så här:

```
Controller → IServiceManager → MovieService → IUnitOfWork → MovieRepository → MovieContext → databas
```

## Projektstruktur

```
MovieApi/                         Startprojekt
├── Extensions/
│   └── ServiceCollectionExtensions.cs   AddServiceLayer(): UnitOfWork, ServiceManager, AutoMapper
├── MovieContext.dgml             Diagram från EF Core Power Tools
└── Program.cs
MovieApi.Presentation/
├── Controllers/                  Movies, Actors, Reviews, Reports
└── AssemblyReference.cs          Pekar ut projektet så att ASP.NET hittar controllers
MovieApi.Service.Contracts/       IServiceManager, IMovieService, IActorService, IReviewService, IReportService
MovieApi.Services/                ServiceManager och en service per område
MovieApi.Core/
├── DomainContracts/              IUnitOfWork och ett repository-interface per entitet
├── DTOs/
│   ├── Actors/
│   ├── Movies/
│   ├── Reviews/
│   ├── Reports/
│   └── Shared/                   PagingParameters, PagedResult, PaginationMetadata
└── Entities/
MovieApi.Data/
├── Configurations/               Fluent API, en klass per entitet
├── Extensions/
│   └── SeedDataExtensions.cs     app.Services.SeedData()
├── Migrations/
├── Repositories/                 Ett repository per entitet, ReportRepository och UnitOfWork
├── MapperProfile.cs              AutoMapper
└── MovieContext.cs
docs/
└── dbcontext-diagram.png         Skärmdump av diagrammet
```

## Designval

- **DTOs för all in- och utdata.** Entiteter skickas aldrig direkt ut ur API:et. Det förhindrar cirkulära referenser vid serialisering och gör att klienten bara ser det den behöver. Separata DTOs för POST och PUT så att reglerna kan skilja sig åt.
- **Repository och Unit of Work.** Varje entitet har ett repository som sköter frågorna mot databasen. `UnitOfWork` samlar alla repositories och sparar med ett enda `CompleteAsync()`, så att flera ändringar sparas tillsammans eller inte alls.
- **ServiceManager.** Controllers får bara in `IServiceManager` och når de olika servicarna genom den. Servicarna skapas med `Lazy<T>`, alltså först när de faktiskt används.
- **Rapporter med projektion.** Rapporterna bygger sina DTOs direkt i LINQ-frågan med `Select`, så att databasen räknar ut summor och snitt och bara skickar tillbaka det som behövs.
- **Fluent API istället för data annotations** för databasregler. Annotations används bara för validering i DTOs.
- **AutoMapper för mappning** mellan entiteter och DTOs. Reglerna finns samlade i `MapperProfile`. Genrer och `MovieDetails` mappas inte automatiskt när en film skapas, eftersom servicen först måste kontrollera att genrerna finns.
- **Genre som många-till-många.** Övning 5 beskriver en genre per film (1:M), men modellen behåller N:M via `MovieGenre`. Filmer har i verkligheten ofta flera genrer, till exempel *Forrest Gump* som både är drama och komedi, och en N:M-modell speglar det utan att man behöver välja bort information. Avvikelsen är godkänd av läraren. Kravet att en film måste kopplas till befintliga genrer uppfylls ändå: minst en genre krävs, och alla angivna genrer måste finnas i databasen.
- **Seeding med extension-metod**, där objekten byggs ihop via navigation properties och EF sätter Id:n och kopplingar.

README skriven med hjälp av AI utifrån projektets kod, granskad av mig.