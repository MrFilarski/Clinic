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
