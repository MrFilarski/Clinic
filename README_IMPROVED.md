# 🏥 Clinic Management System

## 📋 Spis treści
- [Opis projektu](#opis-projektu)
- [Funkcjonalności](#funkcjonalności)
- [Architektura](#architektura)
- [Wymagania](#wymagania)
- [Instalacja](#instalacja)
- [Konfiguracja](#konfiguracja)
- [Uruchamianie](#uruchamianie)
- [API Dokumentacja](#api-dokumentacja)
- [Rozwój](#rozwój)
- [Problemy](#problemy)

## 🎯 Opis projektu
System zarządzania przychodnią medyczną z funkcjami:
- 👤 Rejestracja i autoryzacja użytkowników
- 📅 Zarządzanie wizytami
- 👩‍⚕️ Panel dla personelu medycznego
- 📊 Reporting i analityka

## ⚡ Status funkcjonalności

### ✅ Gotowe
- Struktura projektu (Clean Architecture)
- Baza danych (Entity Framework)
- Frontend (Blazor Server)
- Docker konfiguracja

### ⚠️ Do naprawy (PILNE)
- **AuthService implementacja** - ❌ KRYTYCZNE
- Walidacja danych
- Error handling
- Security headers

### 🔄 W planach
- Unit testy
- Logging (Serilog)
- Email notifications
- File upload
- Mobile responsiveness

## 🏗️ Architektura

```
Clinic/
├── 🎨 Clinic.Web/          # Frontend (Blazor Server)
├── 🔌 Clinic.API/          # Backend REST API
├── 📦 Clinic.Core/         # Models, DTOs, Interfaces
├── 💾 Clinic.Data/         # EF Core, Migrations
└── 🐳 docker-compose.yml   # Infrastructure
```

## 🛠️ Technologie
- **Backend**: .NET 8, ASP.NET Core, Entity Framework Core
- **Frontend**: Blazor Server, Bootstrap 5
- **Database**: SQL Server
- **Auth**: JWT Bearer
- **DevOps**: Docker, Docker Compose

## 🚀 Szybki start

### 1. Wymagania
- .NET 8 SDK
- Docker Desktop
- SQL Server (lokalny lub kontener)

### 2. Klonowanie
```bash
git clone [repo-url]
cd Clinic
```

### 3. Uruchomienie z Docker
```bash
docker compose up --build -d
```

### 4. Uruchomienie lokalne
```bash
# Terminal 1 - API
cd Clinic.API
dotnet run

# Terminal 2 - Web
cd Clinic.Web  
dotnet run
```

## 🔧 Konfiguracja

### Zmienne środowiskowe
```env
# Development
ASPNETCORE_ENVIRONMENT=Development
CONNECTION_STRING=Server=localhost;Database=ClinicDb;Trusted_Connection=true;

# Production  
JWT_SECRET=your-super-secret-key-here
DATABASE_URL=production-connection-string
```

### CORS ustawienia
```json
{
  "CorsSettings": {
    "AllowedOrigins": [
      "http://localhost:5000",
      "https://yourdomain.com"
    ]
  }
}
```

## 📡 API Endpoints

### 🔐 Authentication
```http
POST /api/auth/register    # Rejestracja
POST /api/auth/login       # Logowanie  
GET  /api/auth/me          # Profil użytkownika
PUT  /api/auth/me          # Aktualizacja profilu
POST /api/auth/logout      # Wylogowanie
```

### 👥 Users
```http
GET    /api/users          # Lista użytkowników
GET    /api/users/{id}     # Szczegóły użytkownika
PUT    /api/users/{id}     # Aktualizacja użytkownika
DELETE /api/users/{id}     # Usunięcie użytkownika
```

## 🐛 Znane problemy

### ❌ KRYTYCZNE
1. **AuthService nie jest zaimplementowany**
   - Lokalizacja: `Clinic.API/Services/AuthService.cs`
   - Status: `NotImplementedException`
   - Wpływ: Logowanie/rejestracja nie działa

### ⚠️ WAŻNE
2. **Duplikacja konfiguracji**
   - 3 różne `appsettings.json`
   - Różne connection stringi
   
3. **Bezpieczeństwo**
   - Hardcoded secrets w docker-compose
   - Brak rate limiting
   - Słabe CORS policy

### 📋 TODO Lista
- [ ] Implement AuthService methods
- [ ] Add input validation middleware  
- [ ] Setup proper logging (Serilog)
- [ ] Add unit tests
- [ ] Configure CI/CD
- [ ] Add API versioning
- [ ] Implement caching (Redis)
- [ ] Add health checks

## 🤝 Rozwój

### Dodawanie nowych funkcji
1. Utwórz model w `Clinic.Core/Models/`
2. Dodaj DTO w `Clinic.Core/DTOs/`
3. Extend `ClinicDbContext`
4. Utwórz migration: `dotnet ef migrations add YourMigration`
5. Dodaj controller w `Clinic.API/Controllers/`
6. Utwórz service w `Clinic.API/Services/`
7. Dodaj frontend w `Clinic.Web/Pages/`

### Code Style
- Używaj `PascalCase` dla publicznych members
- Używaj `camelCase` dla prywatnych fields
- Dodawaj XML comments do public API
- Wszystkie metody async powinny zwracać `Task` lub `Task<T>`

## 📞 Kontakt
- Author: MrFilarski
- Email: [your-email]
- GitHub: [your-github]

## 📄 Licencja
MIT License - szczegóły w pliku `LICENSE`

---
⭐ **Jeśli projekt jest pomocny, zostaw gwiazdkę!**
