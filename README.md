# NFZ Clinic – Dokumentacja graficzna

## Architektura projektu

```mermaid
graph TD
    subgraph Frontend (Blazor Server)
        A1[MainLayout.razor]
        A2[NavMenu.razor]
        A3[Pages/*.razor]
        A4[wwwroot (CSS, JS, images)]
    end
    subgraph Backend (API)
        B1[AuthController.cs]
        B2[AuthService.cs]
        B3[ClinicDbContext.cs]
        B4[Models/DTOs]
    end
    subgraph Baza danych
        C1[(SQL Server)]
    end
    A1 --> A2
    A1 --> A3
    A1 --> A4
    A3 -- HTTP (REST) --> B1
    B1 -- DI --> B2
    B2 -- EF Core --> B3
    B3 -- ORM --> C1
    B1 -- DTOs --> B4
    B2 -- DTOs --> B4
```

---

## Opis graficzny
- **Frontend (Blazor Server)**: 
  - `MainLayout.razor` zarządza układem, ładuje menu (`NavMenu.razor`) i strony (`Pages/*.razor`).
  - Pliki statyczne (CSS, JS, obrazy) w `wwwroot`.
- **Backend (API)**:
  - `AuthController.cs` obsługuje żądania REST (logowanie, rejestracja, profil).
  - `AuthService.cs` implementuje logikę autoryzacji i użytkowników.
  - `ClinicDbContext.cs` – dostęp do bazy przez Entity Framework Core.
  - Modele i DTO w `Models/DTOs`.
- **Baza danych**:
  - SQL Server, zarządzany przez EF Core.

---

## Przepływ danych
1. Użytkownik korzysta z Blazor (frontend), np. rejestruje się lub loguje.
2. Blazor wysyła żądanie HTTP do API (`AuthController`).
3. Kontroler wywołuje serwis (`AuthService`), który korzysta z bazy przez `ClinicDbContext`.
4. Odpowiedź wraca do Blazor i jest wyświetlana użytkownikowi.

---

## Schemat katalogów (uproszczony)

```text
Clinic/
├── Clinic.Web/           # Frontend Blazor
│   ├── Shared/           # Layout, menu
│   ├── Pages/            # Strony
│   └── wwwroot/          # Statyczne pliki
├── Clinic.API/           # Backend API
│   ├── Controllers/      # Kontrolery REST
│   ├── Services/         # Logika biznesowa
│   └── ...
├── Clinic.Core/          # Modele, DTO
├── Clinic.Data/          # Migracje, seedy
└── docker-compose.yml    # Uruchamianie całości
```

---

## Przykładowy przepływ logowania

```mermaid
sequenceDiagram
    participant User
    participant Blazor
    participant API
    participant DB
    User->>Blazor: Wpisuje login/hasło
    Blazor->>API: POST /api/auth/login
    API->>DB: Sprawdza dane użytkownika
    DB-->>API: Wynik autoryzacji
    API-->>Blazor: Token JWT lub błąd
    Blazor-->>User: Wyświetla wynik
```

---

## Legenda
- **Strzałki**: kierunek przepływu danych
- **Prostokąty**: pliki/katalogi/kroki
- **Owal**: baza danych

---

## Podgląd diagramów
Aby zobaczyć diagramy, otwórz README.md na GitHubie lub w VS Code z rozszerzeniem obsługującym Mermaid.
# NFZ Clinic – Dokumentacja projektu

## Spis treści
1. [Opis projektu](#opis-projektu)
2. [Wymagania](#wymagania)
3. [Struktura katalogów](#struktura-katalogów)
4. [Uruchamianie aplikacji](#uruchamianie-aplikacji)
5. [System logowania i rejestracji](#system-logowania-i-rejestracji)
6. [Tłumaczenia i atrybuty data-i18n](#tlumaczenia)
7. [Docker](#docker)
8. [Najczęstsze problemy](#problemy)

---

## Opis projektu
NFZ Clinic to aplikacja webowa (Blazor Server) do obsługi przychodni medycznej, umożliwiająca rejestrację, logowanie, zarządzanie wizytami, profilem pacjenta oraz obsługę personelu. Backend oparty o .NET 8, Entity Framework Core i SQL Server.

## Wymagania
- .NET 8 SDK
- Docker Desktop
- Visual Studio 2022+ lub VS Code
- Przeglądarka internetowa

## Struktura katalogów
- `Clinic.Web` – frontend Blazor
- `Clinic.API` – backend REST API
- `Clinic.Core` – modele i DTO
- `Clinic.Data` – migracje i seedy
- `wwwroot/` – statyczne pliki (CSS, obrazy)
- `docker-compose.yml` – uruchamianie całości w Dockerze

## Uruchamianie aplikacji
1. Upewnij się, że Docker Desktop jest uruchomiony.
2. W katalogu głównym projektu uruchom:
   ```pwsh
   docker compose up --build -d
   ```
3. Otwórz przeglądarkę i przejdź pod adres: http://localhost:5000 (lub inny, jeśli zmieniono porty w docker-compose).

## System logowania i rejestracji
- Backend: `Clinic.API/Services/AuthService.cs`, `Clinic.API/Controllers/AuthController.cs`
- JWT, rejestracja, logowanie, zmiana hasła, aktualizacja profilu
- Przykładowe endpointy:
  - `POST /api/auth/register`
  - `POST /api/auth/login`
  - `PUT /api/auth/me` (aktualizacja profilu)

## Tłumaczenia
- Do tłumaczeń UI używany jest atrybut `data-i18n` w zwykłych tagach HTML (np. `<span data-i18n="footer-title">`).
- **Nie wolno** używać `data-i18n` w komponentach Blazor (np. `<PageTitle>`, `<NavMenu>`), bo powoduje to wyjątki.
- Jeśli pojawi się błąd `InvalidOperationException` z informacją o nieznanym atrybucie, usuń `data-i18n` z komponentu Blazor.

## Docker
- Cały projekt uruchamiany jest przez `docker compose up --build -d`.
- Domyślne porty: 5000 (frontend), 5001 (API), 1433 (SQL Server)
- Logi kontenerów można sprawdzić przez Docker Desktop lub polecenie:
  ```pwsh
  docker compose logs -f
  ```

## Najczęstsze problemy
- **Błąd z atrybutem `data-i18n`** – nie używaj go w komponentach Blazor.
- **Brak klasy AuthService** – plik `AuthService.cs` musi zawierać zarówno interfejs, jak i klasę implementującą.
- **Błędy migracji bazy** – sprawdź pliki w `Clinic.Data` i konfigurację połączenia w `appsettings.json`.

---

## Autorzy
- MrFilarski, AI Development Team

---

## Licencja
MIT
