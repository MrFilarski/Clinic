# 🛠️ Git Commit Best Practices - Praktyczny Przewodnik

## 🎯 **Dlaczego małe commity są ważne?**

### ❌ **Problemy z dużymi commitami:**
- Trudny code review
- Niemożliwy rollback pojedynczej zmiany  
- Konflikty podczas merge
- Historia git jest nieczytelna
- Trudne debugowanie z `git bisect`

### ✅ **Korzyści małych commitów:**
- Łatwy code review
- Atomowe zmiany
- Czysta historia
- Łatwe cherry-picking
- Lepsze współdziałanie zespołu

---

## 📏 **Zasady rozmiaru commitów**

### 🟢 **IDEALNE** (1-50 linii)
```bash
feat: Add User model validation
- Add email format validation
- Add password strength requirements
```

### 🟡 **DOBRE** (51-150 linii)  
```bash
refactor: Extract authentication logic to service
- Move login logic from controller to AuthService
- Add proper error handling
- Update unit tests
```

### 🟠 **AKCEPTOWALNE** (151-300 linii)
```bash
feat: Implement complete user registration flow
- Add registration endpoint
- Add email confirmation
- Add validation and error handling
- Add integration tests
```

### 🔴 **ZŁE** (300+ linii)
```bash
# NIGDY tak nie rób!
feat: Complete authentication system with frontend and backend
```

---

## 🔄 **Praktyczne techniki podziału**

### **1. Podział według warstw architektury**
```bash
# Zamiast jednego dużego:
git commit -m "feat: Add user management system"

# Zrób kilka mniejszych:
git commit -m "feat: Add User model and DTOs"
git commit -m "feat: Add UserService with business logic"  
git commit -m "feat: Add UserController with API endpoints"
git commit -m "feat: Add user management UI components"
```

### **2. Podział według funkcjonalności**
```bash
# Zamiast:
git commit -m "fix: Various authentication issues"

# Zrób:
git commit -m "fix: Email validation not working properly"
git commit -m "fix: Password reset token expiration"
git commit -m "fix: Login redirect after successful auth"
```

### **3. Podział według plików**
```bash
# Dodawaj pliki grupami:
git add Models/User.cs Models/UserRole.cs
git commit -m "feat: Add User and UserRole models"

git add Services/AuthService.cs Services/IAuthService.cs  
git commit -m "feat: Add authentication service layer"

git add Controllers/AuthController.cs
git commit -m "feat: Add authentication API endpoints"
```

---

## 🛡️ **Automatyzacja kontroli rozmiaru**

### **Pre-commit Hook**
Utwórz plik `.git/hooks/pre-commit`:

```bash
#!/bin/bash
# Sprawdź rozmiar commitu
lines=$(git diff --cached --numstat | awk '{sum+=$1+$2} END {print sum}')
files=$(git diff --cached --name-only | wc -l)

echo "📊 Commit stats: $lines lines in $files files"

if [ "$lines" -gt 300 ]; then
    echo "❌ BŁĄD: Commit ma $lines linii (max 300)"
    echo "💡 Podziel na mniejsze, logiczne commity"
    exit 1
fi

if [ "$files" -gt 10 ]; then
    echo "⚠️  UWAGA: Commit ma $files plików (może za dużo?)"
fi

echo "✅ Commit przeszedł kontrolę rozmiaru"
```

```bash
# Zrób hook wykonywalny
chmod +x .git/hooks/pre-commit
```

### **Git Alias dla szybkiego commitowania**
```bash
# Dodaj do ~/.gitconfig
[alias]
    cm = commit -m
    quick = "!f() { git add .; echo \"📊 Files staged:\"; git diff --cached --name-only; echo \"\"; read -p \"Commit message: \" msg; git commit -m \"$msg\"; }; f"
    small = "!f() { git status --porcelain | head -5 | cut -c4- | xargs git add; }; f"
```

---

## 🚀 **Workflow dla małych commitów**

### **Krok 1: Przygotowanie**
```bash
# Sprawdź co się zmieniło
git status
git diff

# Dodawaj pliki selektywnie
git add file1.cs file2.cs
# LUB dodaj częściowo
git add -p file.cs
```

### **Krok 2: Commit**
```bash
# Użyj konwencji Conventional Commits
git commit -m "feat: Add user email validation"
git commit -m "fix: Resolve password hashing bug"  
git commit -m "refactor: Extract common validation logic"
git commit -m "docs: Update API documentation"
```

### **Krok 3: Weryfikacja**
```bash
# Sprawdź historię
git log --oneline -10

# Sprawdź statystyki
git log --oneline --stat -5
```

---

## 📋 **Conventional Commits - Prefiksy**

| Prefiks | Opis | Przykład |
|---------|------|----------|
| `feat:` | Nowa funkcjonalność | `feat: Add user registration` |
| `fix:` | Naprawa błędu | `fix: Resolve login validation` |
| `refactor:` | Refaktor bez zmian funkcji | `refactor: Extract auth service` |
| `docs:` | Dokumentacja | `docs: Update API guide` |
| `style:` | Formatowanie, style | `style: Fix code indentation` |
| `test:` | Testy | `test: Add unit tests for auth` |
| `chore:` | Maintenance | `chore: Update dependencies` |

---

## 🔧 **Narzędzia pomocnicze**

### **VS Code Extensions**
- `Conventional Commits` - pomaga w pisaniu commitów
- `GitLens` - zaawansowana integracja z git
- `Git Graph` - wizualizacja historii

### **Commitizen**
```bash
npm install -g commitizen cz-conventional-changelog
echo '{"commitizen": {"path": "cz-conventional-changelog"}}' > package.json

# Użycie
git cz  # zamiast git commit
```

---

## 📚 **Przykłady z praktyki**

### ❌ **ŹLE - Jeden gigantyczny commit:**
```
9f440f7 "Dokumentacja projektu, naprawy data-i18n, poprawki backendu i uruchamianie w Dockerze"
- 141 files changed, 11,641 insertions(+), 1,103 deletions(-)
```

### ✅ **DOBRZE - Seria małych commitów:**
```
d6f4fce feat: Add NuGet packages for health checks and logging (2 lines)
b39d3bf refactor: Consolidate DTO files (52 lines)  
1f9152e fix: Improve Settlement model with proper business logic (44 lines)
cf6f1b8 feat: Add Repository pattern infrastructure (108 lines)
4f0638e feat: Add Unit of Work pattern (88 lines)
7a0ce87 feat: Add global error handling middleware (108 lines)
```

---

## 🎯 **Podsumowanie**

### **Złota zasada:**
> **"Jeden commit = jedna logiczna zmiana"**

### **Praktyczne limity:**
- ✅ **1-50 linii**: Idealnie
- 🟡 **51-150 linii**: Dobrze  
- 🟠 **151-300 linii**: Akceptowalne
- ❌ **300+ linii**: Podziel!

### **Pamiętaj:**
- Commit wczesnie i często
- Każdy commit powinien działać
- Opisuj CO i DLACZEGO, nie JAK
- Używaj konwencji Conventional Commits

**Happy committing! 🚀**
