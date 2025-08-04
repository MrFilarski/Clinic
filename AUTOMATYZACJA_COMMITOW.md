# 🤖 Automatyzacja Higieny Commitów

## 🎯 **Cel**
Automatyczne zapewnienie wysokiej jakości commitów poprzez:
- Kontrolę rozmiaru commitów
- Walidację wiadomości (Conventional Commits)
- Sprawdzanie bezpieczeństwa (sekrety, duże pliki)
- Kontrolę składni plików

---

## 🛠️ **Instalacja**

### **Windows (PowerShell)**
```powershell
# Uruchom w katalogu projektu
.\.git-hooks\install-hooks.ps1
```

### **Linux/macOS (Bash)**
```bash
# Uruchom w katalogu projektu
bash .git-hooks/install-hooks.sh
```

### **VS Code (Recommended)**
1. Otwórz Command Palette (`Ctrl+Shift+P`)
2. Wybierz `Tasks: Run Task`
3. Wybierz `Install Git Hooks`

---

## 🛡️ **Co sprawdza automatyzacja?**

### **Pre-commit Hook** 
✅ **Rozmiar commitu**
- ❌ Blokuje commity > 300 linii
- ⚠️ Ostrzega przy > 150 liniach
- ✅ Zachęca do commitów < 50 linii

✅ **Liczba plików**
- ⚠️ Ostrzega przy > 15 plikach w commicie

✅ **Duże pliki**
- ❌ Blokuje pliki > 1MB
- 💡 Sugeruje Git LFS

✅ **Pliki tymczasowe**
- ⚠️ Ostrzega przed `.tmp`, `.log`, `~` itp.

✅ **Bezpieczeństwo**
- ❌ Blokuje potencjalne sekrety/hasła
- 🔍 Szuka wzorców: `password=`, `api_key=` itp.

✅ **Jakość kodu**
- ⚠️ Ostrzega przed TODO/FIXME
- ✅ Sprawdza składnię JSON

### **Commit-msg Hook**
✅ **Format Conventional Commits**
```bash
# Poprawne formaty:
feat: Add user authentication
fix: Resolve login validation bug
docs: Update API documentation
refactor: Extract service layer
```

✅ **Długość tytułu**
- ❌ Blokuje < 10 lub > 72 znaków
- 💡 Idealna długość: 50 znaków

✅ **Formatowanie**
- Wielka litera po `:` 
- Brak kropki na końcu
- Pusta linia między tytułem a opisem
- Opis max 80 znaków na linię

✅ **Kontrola jakości**
- ❌ Blokuje markery konfliktów (`<<<<<<<`)
- ⚠️ Ostrzega przed WIP/TODO

### **Post-commit Hook**
📊 **Raportowanie**
- Statystyki commitu (pliki, linie)
- Ocena rozmiaru commitu
- Status relative do origin/master
- Kontekst ostatnich commitów

---

## 🎨 **Integracja z VS Code**

### **Zainstalowane ustawienia:**
- Rulers at 50, 72, 80 znaków
- Walidacja wiadomości commitów
- GitLens integration
- Git Graph visualization

### **Polecane rozszerzenia:**
- `Conventional Commits` - pomoc w pisaniu commitów
- `GitLens` - zaawansowane funkcje git
- `Git Graph` - wizualizacja historii
- `PowerShell` - obsługa skryptów .ps1

### **Dostępne zadania (Tasks):**
- `Install Git Hooks` - instalacja hooków
- `Test Pre-commit Hook` - test kontroli pre-commit

---

## 📋 **Przykłady użycia**

### **✅ Dobry commit:**
```bash
git add UserService.cs IUserService.cs
git commit -m "feat: Add user service with validation

- Implement IUserService interface
- Add email format validation
- Add password strength requirements
- Include unit tests"
```

### **❌ Blokowany commit:**
```bash
# Za duży rozmiar
git add . # 500+ files
git commit -m "fix: everything"
# ❌ BŁĄD: Commit ma 2000+ linii (max 300)

# Zły format
git commit -m "fixed login"
# ❌ BŁĄD: Niepoprawny format Conventional Commits

# Potencjalne sekrety
git add config.cs # zawiera password="secret123"
git commit -m "feat: Add config"
# ❌ BŁĄD: Potencjalne sekrety w kodzie!
```

### **⚠️ Ostrzeżenia:**
```bash
# Duży ale akceptowalny
git add AuthController.cs # 200 linii
git commit -m "refactor: Improve AuthController structure"
# ⚠️ UWAGA: Duży commit (200 linii)
# ✅ Commit może zostać utworzony

# TODO w kodzie
git add Service.cs # zawiera // TODO: Implement caching
git commit -m "feat: Add caching service"
# ⚠️ UWAGA: Znaleziono TODO/FIXME
# ✅ Commit może zostać utworzony
```

---

## 🔧 **Konfiguracja i dostosowanie**

### **Zmiana limitów rozmiaru:**
Edytuj `.git-hooks/pre-commit`:
```bash
# Linia ~23
if [ "${lines:-0}" -gt 300 ]; then  # Zmień na 500 dla większych commitów
```

### **Dodanie nowych wzorców sekretów:**
```bash
# Linia ~47
secrets=$(git diff --cached | grep -iE '(password|secret|api_key|token|key|database_url)\s*[:=]\s*["\']?[^"\'\s]{8,}' || true)
```

### **Wyłączenie konkretnych kontroli:**
Zakomentuj sekcje w `.git-hooks/pre-commit`:
```bash
# 6. Sprawdź czy nie ma secrets/haseł
# echo -e "${BLUE}🔐 Sprawdzanie potencjalnych sekretów...${NC}"
# (cała sekcja)
```

### **Tymczasowe wyłączenie:**
```bash
# Pomiń wszystkie hooki dla jednego commitu
git commit --no-verify -m "emergency fix"

# Wyłącz hooki na stałe (nie zalecane)
rm .git/hooks/pre-commit .git/hooks/commit-msg .git/hooks/post-commit
```

---

## 🚀 **Korzyści automatyzacji**

### **Dla developera:**
- ✅ Automatic enforcement of best practices
- ✅ Immediate feedback on commit quality
- ✅ No need to remember rules manually
- ✅ Consistent commit history

### **Dla zespołu:**
- ✅ Standardized commit messages
- ✅ Easier code reviews
- ✅ Better git history for debugging
- ✅ Reduced security risks

### **Dla projektu:**
- ✅ Professional git history
- ✅ Better documentation through commits
- ✅ Easier maintenance and rollbacks
- ✅ Automated quality gates

---

## 📞 **Pomoc i rozwiązywanie problemów**

### **Hook się nie uruchamia:**
```bash
# Sprawdź uprawnienia
ls -la .git/hooks/
# Dodaj uprawnienia wykonywania
chmod +x .git/hooks/pre-commit
```

### **Błąd "python not found":**
- Zainstaluj Python 3.x
- Lub zakomentuj sekcję walidacji JSON

### **Hook blokuje poprawny commit:**
- Użyj `--no-verify` jako obejście
- Sprawdź komunikat błędu i popraw kod
- Zgłoś problem jeśli hook jest zbyt restrykcyjny

### **Dostosowanie do projektu:**
- Edytuj pliki w `.git-hooks/`
- Uruchom ponownie installer
- Przetestuj na przykładowym commicie

---

## 📚 **Dodatkowe zasoby**

- [Conventional Commits](https://www.conventionalcommits.org/)
- [Git Hooks Documentation](https://git-scm.com/book/en/v2/Customizing-Git-Git-Hooks)
- [GitLens Extension](https://marketplace.visualstudio.com/items?itemName=eamodio.gitlens)
- [Git Best Practices](./GIT_BEST_PRACTICES.md)

**Pamiętaj: Celem hooków jest pomoc, nie utrudnianie pracy! 🎯**
