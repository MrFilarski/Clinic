# 🛠️ Instalator Git Hooks dla higieny commitów (PowerShell)
# Automatyczna instalacja hooków w projekcie Windows

Write-Host "🔧 Instalowanie Git Hooks dla higieny commitów..." -ForegroundColor Blue

# Sprawdź czy jesteśmy w repozytorium git
if (-not (Test-Path ".git")) {
    Write-Host "❌ BŁĄD: Nie jesteś w repozytorium git!" -ForegroundColor Red
    exit 1
}

# Utwórz katalog hooks jeśli nie istnieje
if (-not (Test-Path ".git\hooks")) {
    New-Item -ItemType Directory -Path ".git\hooks" -Force | Out-Null
    Write-Host "📁 Utworzono katalog .git\hooks" -ForegroundColor Blue
}

# Kopiuj hooki
Write-Host "📋 Kopiowanie hooków..." -ForegroundColor Blue

$hooks = @("pre-commit", "commit-msg", "post-commit")

foreach ($hook in $hooks) {
    $sourcePath = ".git-hooks\$hook"
    $destPath = ".git\hooks\$hook"
    
    if (Test-Path $sourcePath) {
        Copy-Item $sourcePath $destPath -Force
        Write-Host "✅ Zainstalowano: $hook" -ForegroundColor Green
    } else {
        Write-Host "⚠️  Brak pliku: $sourcePath" -ForegroundColor Yellow
    }
}

# Sprawdź czy są wymagane narzędzia
Write-Host "🔍 Sprawdzanie wymaganych narzędzi..." -ForegroundColor Blue

# Python dla walidacji JSON
try {
    python --version | Out-Null
    Write-Host "✅ Python dostępny" -ForegroundColor Green
} catch {
    Write-Host "⚠️  Python nie znaleziony - walidacja JSON może nie działać" -ForegroundColor Yellow
}

# Git
try {
    git --version | Out-Null
    Write-Host "✅ Git dostępny" -ForegroundColor Green
} catch {
    Write-Host "❌ Git nie znaleziony!" -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "🎉 Instalacja zakończona pomyślnie!" -ForegroundColor Green
Write-Host ""
Write-Host "📋 Zainstalowane hooki:" -ForegroundColor Blue
Write-Host "   🛡️  pre-commit   - Kontrola przed commitem"
Write-Host "   📝 commit-msg   - Walidacja wiadomości"
Write-Host "   🚀 post-commit  - Raportowanie po commicie"
Write-Host ""
Write-Host "💡 Następny commit będzie automatycznie sprawdzony!" -ForegroundColor Yellow
Write-Host ""
Write-Host "🔧 Aby wyłączyć hooki tymczasowo:" -ForegroundColor Blue
Write-Host "   git commit --no-verify -m `"message`""
Write-Host ""
Write-Host "📚 Aby zobaczyć co sprawdzają hooki:" -ForegroundColor Blue
Write-Host "   Get-Content .git\hooks\pre-commit"
Write-Host ""
