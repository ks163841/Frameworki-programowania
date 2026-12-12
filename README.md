# IT Inventory – ewidencja sprzętu IT

## 1. Opis projektu

Aplikacja do ewidencji sprzętu informatycznego w firmie lub szkole. Jest przeznaczona dla administratorów IT, którzy chcą wiedzieć, jaki sprzęt posiadają i kto go aktualnie używa.

Najważniejsze funkcje:
* lista sprzętu z podglądem szczegółów (strona dynamiczna `/sprzet/{id}`),
* dodawanie, edycja i usuwanie sprzętu,
* rejestracja wypożyczeń, oznaczanie zwrotów i usuwanie wypożyczeń,
* walidacja danych w interfejsie i na serwerze,
* komunikaty ładowania i błędów, interfejs responsywny (komputer i telefon).

Strony aplikacji:

| Adres | Opis |
|-------|------|
| `/` | Strona startowa z linkami do sekcji. |
| `/sprzet` | Lista sprzętu (karty), przejście do szczegółów i edycji, usuwanie. |
| `/sprzet/nowy` | Formularz dodawania sprzętu. |
| `/sprzet/{id}` | Szczegóły sprzętu (strona dynamiczna), edycja i usuwanie. |
| `/sprzet/{id}/edytuj` | Formularz edycji sprzętu. |
| `/wypozyczenia` | Lista wypożyczeń, nowe wypożyczenie, zwrot, usuwanie. |

## 2. Wykorzystane frameworki

| Nazwa | Wersja | Kategoria | Rola w projekcie | Wykorzystane elementy |
|-------|--------|-----------|------------------|-----------------------|
| ASP.NET Core Web API | 10.0 | A | Backend, REST API | kontrolery, routing atrybutowy, walidacja DataAnnotations, CORS, serwowanie plików statycznych klienta, middleware (obsługa błędów, HSTS, nagłówki) |
| Entity Framework Core (SQLite) | 10.0.13 | A | Dostęp do bazy danych | `DbContext`, migracje (uruchamiane przy starcie), relacja sprzęt–wypożyczenia |
| Blazor WebAssembly | 10.0.16 | A | Interfejs użytkownika | routing stron (`@page`, parametr `{Id:int}`), komponenty wielokrotnego użytku, `EditForm` z `DataAnnotationsValidator`, `HttpClient` |
| Bootstrap | 5.3.3 | B | Wygląd i responsywność | siatka (`row`/`col-*`), navbar, karty, formularze, przyciski, alerty, spinner |
| Playwright for .NET (NUnit) | 1.66.0 | C | Testy end-to-end | `PageTest`, lokatory, asercje `Expect`, `APIRequest`, Chromium |

Dodatkowo: Swashbuckle (Swagger UI, tylko w Development) i DotNetEnv (wczytywanie `.env`).

## 3. Wymagania

* .NET SDK 10 lub nowszy (projekty mają `net10.0`),
* Windows PowerShell lub inna powłoka (Node.js nie jest potrzebny),
* przeglądarka Chromium dla testów (instalowana poleceniem z sekcji 5).

## 4. Instalacja i uruchomienie

### Konfiguracja `.env`

Skopiuj `.env.example` do `.env` (plik `.env` jest w `.gitignore`) i uzupełnij wartości:

| Zmienna | Opis | Przykład |
|---------|------|----------|
| `ASPNETCORE_ENVIRONMENT` | Tryb pracy (`Development` / `Production`) | `Production` |
| `ASPNETCORE_URLS` | Adres, pod którym nasłuchuje aplikacja | `http://localhost:5080` |
| `ConnectionStrings__DefaultConnection` | Połączenie z bazą SQLite | `Data Source=it_inventory.db` |
| `CorsOrigins` | Dozwolone originy CORS (po przecinku), potrzebne tylko gdy UI działa pod innym adresem niż API | `http://localhost:5080` |
| `BASE_URL` | Adres aplikacji używany przez testy | `http://localhost:5080` |

### Wersja produkcyjna (API serwuje UI, jeden adres)

```
cp .env.example .env        (w PowerShell: Copy-Item .env.example .env)
dotnet publish ITInventory -c Release -o publish
cd publish
dotnet ITInventory.dll
```

Aplikacja jest dostępna pod adresem z `ASPNETCORE_URLS` (np. `http://localhost:5080`). Baza jest tworzona automatycznie (migracje przy starcie). Plik `.env` jest wczytywany z bieżącego lub nadrzędnego katalogu.

### Tryb deweloperski

W Visual Studio ustaw wiele projektów startowych (`ITInventory` i `ITInventory.Client`) i uruchom F5 albo w dwóch terminalach:
```
dotnet run --project ITInventory --launch-profile https
dotnet run --project ITInventory.Client --launch-profile https
```
Interfejs: `https://localhost:7112`, API i Swagger: `https://localhost:7222/swagger`. Adres API klienta jest w `ITInventory.Client/wwwroot/appsettings.json`.

## 5. Uruchomienie testów

Testy działają na uruchomionej aplikacji (patrz sekcja 4) pod adresem `BASE_URL` (domyślnie `http://localhost:5080`).

```
dotnet build ITInventory.Tests
powershell -File ITInventory.Tests\bin\Debug\net10.0\playwright.ps1 install chromium
dotnet test ITInventory.Tests
```

Testowane scenariusze (8 testów Playwright):
* nawigacja ze strony głównej do wypożyczeń,
* dodanie sprzętu – pojawia się na liście,
* edycja sprzętu – zmiana nazwy,
* usunięcie sprzętu – znika z listy,
* **negatywne:** wysłanie pustego formularza – komunikaty walidacji, brak zapisu,
* **negatywne:** data zakupu z przyszłości – formularz odrzucony,
* **negatywne:** szczegóły nieistniejącego sprzętu – komunikat błędu,
* **negatywne:** `POST /api/equipment` z niepoprawnymi danymi – serwer zwraca `400`.

## 6. API

Wszystkie endpointy zwracają JSON. Dokumentacja Swagger jest dostępna w trybie Development pod `/swagger`.

| Metoda | Adres | Opis | Odpowiedzi |
|--------|-------|------|------------|
| GET | `/api/equipment` | lista sprzętu | 200 |
| GET | `/api/equipment/{id}` | szczegóły sprzętu | 200, 404 |
| POST | `/api/equipment` | dodanie sprzętu | 201, 400 |
| PUT | `/api/equipment/{id}` | edycja sprzętu | 204, 400, 404 |
| DELETE | `/api/equipment/{id}` | usunięcie sprzętu | 204, 404 |
| GET | `/api/loans` | lista wypożyczeń (z danymi sprzętu) | 200 |
| GET | `/api/loans/{id}` | szczegóły wypożyczenia | 200, 404 |
| POST | `/api/loans` | nowe wypożyczenie | 201, 400 |
| PUT | `/api/loans/{id}` | edycja wypożyczenia (np. zwrot) | 204, 400, 404 |
| DELETE | `/api/loans/{id}` | usunięcie wypożyczenia | 204, 404 |

**Żądanie (`POST /api/equipment`):**
```http
POST http://localhost:5080/api/equipment
Content-Type: application/json

{
  "name": "Dell Latitude 5540",
  "serialNumber": "SN-DEL-998877",
  "category": "Laptop",
  "purchaseDate": "2026-01-15T00:00:00"
}
```

**Odpowiedź (`201 Created`):**
```json
{
  "id": 1,
  "name": "Dell Latitude 5540",
  "serialNumber": "SN-DEL-998877",
  "category": "Laptop",
  "purchaseDate": "2026-01-15T00:00:00",
  "loans": []
}
```

**Niepoprawne dane (`400 Bad Request`):** odpowiedź z listą błędów dla poszczególnych pól (`errors`).

**Żądanie (`POST /api/loans`):**
```json
{ "borrowerName": "Jan Kowalski", "equipmentId": 1 }
```

## 7. Bezpieczeństwo

**Audyt zależności** (`dotnet list <projekt> package --vulnerable --include-transitive`, wykonany dla `ITInventory`, `ITInventory.Client` i `ITInventory.Tests`): brak pakietów z znanymi podatnościami, także tranzytywnych. Odpowiednik `npm audit` dla ekosystemu .NET; wynik należy powtarzać przy aktualizacji pakietów.

Zastosowane zabezpieczenia:
* konfiguracja w zmiennych środowiskowych (`.env` w `.gitignore`, w repozytorium tylko `.env.example`); w repozytorium i historii commitów nie ma haseł ani kluczy,
* walidacja po stronie serwera (DataAnnotations: pola wymagane, długości, data zakupu nie z przyszłości, `EquipmentId` > 0) – niepoprawne dane dają `400`,
* w Production: wyłączony Swagger, ogólny komunikat błędu `500` bez szczegółów wyjątku, HSTS,
* nagłówki `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`, `Referrer-Policy: no-referrer`,
* CORS ograniczony do jawnie wskazanych originów (`CorsOrigins`),
* zapytania do bazy przez EF Core (parametryzowane – ochrona przed SQL injection), a Blazor koduje wyświetlane dane (ochrona przed XSS).

