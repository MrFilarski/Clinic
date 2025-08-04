# 🌿 Git Branches - Przewodnik dla Projektu Clinic

## 🎯 **Dlaczego używać branches?**

### ✅ **Korzyści:**
- **Izolacja funkcjonalności** - każda nowa funkcja w osobnej gałęzi
- **Bezpieczne eksperymenty** - można testować bez wpływu na main
- **Współpraca zespołowa** - każdy developer na swojej gałęzi
- **Code review** - Pull Requests przed merge
- **Łatwy rollback** - można cofnąć całą funkcjonalność
- **Historia zmian** - czytelna historia rozwoju

---

## 🏗️ **Strategia branching dla Clinic**

### **Główne gałęzie:**
```
master (production-ready)
├── develop (integration branch)
├── feature/user-authentication
├── feature/appointment-booking  
├── hotfix/login-bug
└── release/v1.2.0
```

### **Typy gałęzi:**

#### **1. 🌱 master/main** 
- **Cel**: Stabilny kod gotowy do produkcji
- **Merge**: Tylko z `develop` lub `hotfix/*`
- **Ochrona**: Wymagany code review

#### **2. 🔧 develop**
- **Cel**: Integracja wszystkich funkcjonalności
- **Merge**: Z `feature/*` branches
- **Testing**: Środowisko testowe

#### **3. ⭐ feature/**
- **Cel**: Nowe funkcjonalności
- **Naming**: `feature/nazwa-funkcjonalnosci`
- **Lifetime**: Do ukończenia feature

#### **4. 🚨 hotfix/**  
- **Cel**: Pilne naprawy w produkcji
- **Naming**: `hotfix/opis-problemu`
- **Merge**: Do `master` i `develop`

#### **5. 🎁 release/**
- **Cel**: Przygotowanie wersji do produkcji
- **Naming**: `release/v1.2.0`
- **Activities**: Bug fixes, dokumentacja

---

## 🚀 **Praktyczne przykłady dla Clinic**

### **Scenario 1: Nowa funkcjonalność - System powiadomień**

```bash
# 1. Utwórz feature branch
git checkout develop
git pull origin develop
git checkout -b feature/notification-system

# 2. Pracuj nad funkcjonalnością
git add NotificationService.cs
git commit -m "feat: Add email notification service"

git add NotificationController.cs  
git commit -m "feat: Add notification API endpoints"

git add notification-tests.cs
git commit -m "test: Add notification service tests"

# 3. Push i Pull Request
git push origin feature/notification-system
# Utwórz PR: feature/notification-system -> develop
```

### **Scenario 2: Pilna naprawa - Błąd logowania**

```bash
# 1. Hotfix z master
git checkout master
git pull origin master
git checkout -b hotfix/login-validation-fix

# 2. Napraw błąd
git add AuthService.cs
git commit -m "fix: Resolve email validation in login"

# 3. Merge do master i develop
git checkout master
git merge hotfix/login-validation-fix
git push origin master

git checkout develop  
git merge hotfix/login-validation-fix
git push origin develop

# 4. Usuń branch
git branch -d hotfix/login-validation-fix
```

### **Scenario 3: Release - Wersja 1.2.0**

```bash
# 1. Utwórz release branch
git checkout develop
git pull origin develop
git checkout -b release/v1.2.0

# 2. Finalize release
git add CHANGELOG.md
git commit -m "docs: Update changelog for v1.2.0"

git add version.txt
git commit -m "chore: Bump version to 1.2.0"

# 3. Merge do master i tag
git checkout master
git merge release/v1.2.0
git tag -a v1.2.0 -m "Release version 1.2.0"
git push origin master --tags

# 4. Merge do develop
git checkout develop
git merge release/v1.2.0
git push origin develop
```

---

## 🛠️ **Komendy Git dla branches**

### **Podstawowe operacje:**
```bash
# Lista wszystkich gałęzi
git branch -a

# Utwórz nową gałąź
git checkout -b feature/nowa-funkcjonalnosc

# Przełącz na istniejącą gałąź  
git checkout develop

# Usuń gałąź (lokalnie)
git branch -d feature/zakonczona-funkcjonalnosc

# Usuń gałąź (remote)
git push origin --delete feature/zakonczona-funkcjonalnosc

# Status gałęzi względem origin
git status -sb
```

### **Synchronizacja:**
```bash
# Pobierz wszystkie remote branches
git fetch origin

# Pull z tracking branch
git pull

# Push nowej gałęzi
git push -u origin feature/nowa-funkcjonalnosc

# Ustaw tracking dla istniejącej gałęzi
git branch --set-upstream-to=origin/develop develop
```

### **Merge strategies:**
```bash
# Fast-forward merge (prostą linia)
git merge feature/small-fix

# Merge commit (zachowuje historie)
git merge --no-ff feature/big-feature

# Squash merge (jeden commit)
git merge --squash feature/multiple-commits

# Rebase (przepisuje historie)
git checkout feature/my-feature
git rebase develop
```

---

## 📋 **Naming conventions dla Clinic**

### **Feature branches:**
- `feature/user-authentication`
- `feature/appointment-booking`
- `feature/patient-portal`
- `feature/doctor-dashboard`
- `feature/payment-integration`

### **Bugfix branches:**
- `bugfix/login-timeout`
- `bugfix/appointment-overlap`
- `bugfix/email-validation`

### **Hotfix branches:**
- `hotfix/security-vulnerability`
- `hotfix/database-connection`
- `hotfix/payment-gateway-down`

### **Release branches:**
- `release/v1.0.0`
- `release/v1.1.0-beta`
- `release/v2.0.0-rc1`

### **Experimental branches:**
- `experiment/new-ui-framework`
- `experiment/microservices-migration`
- `poc/ai-diagnosis-assistant`

---

## 🔄 **Workflow dla zespołu**

### **Daily workflow:**
```bash
# Rano - aktualizacja
git checkout develop
git pull origin develop

# Utwórz feature branch
git checkout -b feature/today-task

# Pracuj i commituj
git add .
git commit -m "feat: Add patient search functionality"

# Wieczorem - push
git push origin feature/today-task
```

### **Code Review Process:**
1. **Developer** tworzy feature branch
2. **Developer** pushuje i tworzy Pull Request
3. **Reviewer** sprawdza kod i testuje
4. **Reviewer** zatwierdza lub prosi o zmiany
5. **Developer** adresuje uwagi
6. **Maintainer** merges do develop

### **Release Process:**
1. Wszystkie features w `develop`
2. Testy integracyjne
3. Create `release/vX.Y.Z` branch
4. Bug fixes w release branch
5. Merge do `master` z tagiem
6. Deploy do produkcji

---

## 🛡️ **Ochrona gałęzi**

### **Ustawienia dla master:**
```bash
# Wymagaj Pull Request
# Wymagaj code review (min 1 osoba)
# Wymagaj status checks (CI/CD)
# Wymagaj aktualną gałąź przed merge
# Nie pozwalaj na force push
```

### **Automatyzacja:**
```bash
# .github/workflows/branch-protection.yml
name: Branch Protection
on:
  pull_request:
    branches: [master, develop]
jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v2
      - name: Run tests
        run: dotnet test
```

---

## 🎯 **Przykładowy setup dla Clinic**

### **Inicjalizacja develop branch:**
```bash
# Utwórz develop z master
git checkout master
git checkout -b develop
git push -u origin develop

# Ustaw develop jako default dla PRs
# (w GitHub/GitLab settings)
```

### **Przykładowe feature branches:**
```bash
# Authentication system
git checkout -b feature/jwt-authentication develop

# Appointment booking
git checkout -b feature/appointment-crud develop

# Email notifications
git checkout -b feature/email-service develop

# Doctor dashboard
git checkout -b feature/doctor-dashboard develop

# Patient portal
git checkout -b feature/patient-portal develop
```

---

## 📊 **Monitoring i analityka**

### **Przydatne komendy:**
```bash
# Porównaj gałęzie
git diff master..develop

# Historia merges
git log --graph --oneline --all

# Statystyki gałęzi
git show-branch

# Kto pracuje nad czym
git for-each-ref --format='%(authorname) %(refname)' refs/remotes

# Nieaktywne gałęzie
git for-each-ref --format='%(refname:short) %(committerdate)' refs/heads | sort -k2
```

### **Cleaning up:**
```bash
# Usuń merged branches
git branch --merged develop | grep -v "develop\|master" | xargs -n 1 git branch -d

# Usuń remote tracking branches
git remote prune origin

# Pokaż stale branches
git for-each-ref --format='%(refname:short) %(committerdate:relative)' refs/heads | grep -v "master\|develop"
```

---

## 🎮 **Git Flow vs GitHub Flow**

### **Git Flow (Complex projects):**
```
master ← hotfix ← develop ← feature
           ↑         ↑
       release ←─────┘
```

### **GitHub Flow (Simple projects):**
```
master ← feature branches
```

### **Recommendation dla Clinic:**
**Start z GitHub Flow, ewoluuj do Git Flow**

---

## 🔧 **Narzędzia i integracje**

### **VS Code Extensions:**
- **GitLens** - zaawansowane funkcje git
- **Git Graph** - wizualizacja gałęzi
- **Git History** - historia plików

### **CLI Tools:**
```bash
# Git Flow extension
git flow init
git flow feature start notification-system
git flow feature finish notification-system

# Hub CLI (GitHub)
hub checkout https://github.com/user/repo/pull/123
hub pull-request -m "Add notification system"
```

### **Aliasy:**
```bash
# ~/.gitconfig
[alias]
    co = checkout
    br = branch
    st = status
    cm = commit
    new = checkout -b
    del = branch -d
    sync = !git checkout develop && git pull origin develop
    feature = !git checkout develop && git pull && git checkout -b
```

---

## 🚨 **Najczęstsze błędy i jak ich unikać**

### **❌ Częste problemy:**
1. **Praca bezpośrednio na master**
   ```bash
   # ✅ Zamiast tego:
   git checkout -b feature/my-work master
   ```

2. **Zapomnienie o pull przed nowym branch**
   ```bash
   # ✅ Zawsze:
   git checkout develop && git pull origin develop
   git checkout -b feature/new-work
   ```

3. **Merge conflicts**
   ```bash
   # ✅ Regularnie rebase:
   git checkout feature/my-branch
   git rebase develop
   ```

4. **Zbyt duże branches**
   ```bash
   # ✅ Małe, focused branches
   # ❌ feature/everything
   # ✅ feature/user-login, feature/user-profile
   ```

---

## 📚 **Następne kroki dla Clinic**

### **Faza 1: Setup (Dzisiaj)**
- [ ] Utwórz `develop` branch
- [ ] Ustaw branch protection rules
- [ ] Skonfiguruj CI/CD dla PR

### **Faza 2: Team adoption (Tydzień 1-2)**
- [ ] Szkolenie zespołu z branching
- [ ] Pierwsze feature branches
- [ ] Code review process

### **Faza 3: Advanced (Miesiąc 1-2)**
- [ ] Automatyzacja testing
- [ ] Release automation  
- [ ] Monitoring branch health

---

**Branches to potężne narzędzie - użyj ich mądrze! 🌿**
