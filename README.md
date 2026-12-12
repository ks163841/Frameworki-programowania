# IT Equipment Inventory – Backend API

## Instrukcja uruchomienia

1. Przejdź do katalogu projektu i przywróć pakiety NuGet:
   ```bash
   cd ITInventory
   dotnet restore
   ```
2. Zaktualizuj bazę danych SQLite za pomocą migracji EF Core:
   ```bash
   dotnet ef database update
   ```
3. Uruchom aplikację:
   ```bash
   dotnet run
   ```
4. Otwórz dokumentację Swagger UI w przeglądarce (domyślnie pod adresem `https://localhost:7222/swagger`).

---

## Lista endpointów

### Sprzęt (`/api/equipment`)

* **`GET /api/equipment`** – zwraca listę całego sprzętu w inwentarzu (`200 OK`).
* **`GET /api/equipment/{id}`** – zwraca szczegóły sprzętu o podanym `id` (`200 OK` lub `404 Not Found`).
* **`POST /api/equipment`** – dodaje nowy sprzęt (`201 Created` lub `400 Bad Request`).
* **`PUT /api/equipment/{id}`** – aktualizuje dane istniejącego sprzętu o podanym `id` (`204 No Content`, `400 Bad Request` lub `404 Not Found`).
* **`DELETE /api/equipment/{id}`** – usuwa sprzęt o podanym `id` (`204 No Content` lub `404 Not Found`).

### Wypożyczenia (`/api/loans`)

* **`GET /api/loans`** – zwraca listę wypożyczeń wraz z powiązanym sprzętem (`200 OK`).
* **`GET /api/loans/{id}`** – zwraca szczegóły wypożyczenia o podanym `id` (`200 OK` lub `404 Not Found`).
* **`POST /api/loans`** – rejestruje nowe wypożyczenie dla istniejącego sprzętu (`201 Created` lub `400 Bad Request`).
* **`PUT /api/loans/{id}`** – aktualizuje wypożyczenie, np. oznacza zwrot sprzętu (`204 No Content`, `400 Bad Request` lub `404 Not Found`).
* **`DELETE /api/loans/{id}`** – usuwa wypożyczenie o podanym `id` (`204 No Content` lub `404 Not Found`).

---

## Przykład żądania i odpowiedzi

**Żądanie (`POST /api/equipment`):**
```http
POST https://localhost:7222/api/equipment
Content-Type: application/json
```
```json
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

---

## Interfejs użytkownika (ITInventory.Client)

Aplikacja Blazor WebAssembly z Bootstrapem 5, komunikuje się z API z powyższych endpointów. Adres API ustawia się w `ITInventory.Client/wwwroot/appsettings.json`.

### Uruchomienie

W Visual Studio ustaw wiele projektów startowych (`ITInventory` i `ITInventory.Client`) i uruchom (F5) albo w dwóch terminalach:
```bash
dotnet run --project ITInventory --launch-profile https
dotnet run --project ITInventory.Client --launch-profile https
```
Interfejs jest dostępny pod `https://localhost:7112`.

### Strony

| Adres | Opis |
|-------|------|
| `/` | Strona startowa z linkami do sekcji aplikacji. |
| `/sprzet` | Lista sprzętu (karty), dodawanie, przejście do szczegółów i edycji, usuwanie. |
| `/sprzet/nowy` | Formularz dodawania sprzętu z walidacją. |
| `/sprzet/{id}` | Szczegóły sprzętu o danym `id` (strona dynamiczna), edycja i usuwanie. |
| `/sprzet/{id}/edytuj` | Formularz edycji sprzętu z walidacją. |
| `/wypozyczenia` | Lista wypożyczeń, rejestracja nowego wypożyczenia, oznaczanie zwrotu i usuwanie. |

Podczas ładowania danych wyświetlany jest wskaźnik ładowania, a przy błędach komunikat z przyciskiem ponowienia.