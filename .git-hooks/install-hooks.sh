#!/bin/bash

# 🛠️ Instalator Git Hooks dla higieny commitów
# Automatyczna instalacja hooków w projekcie

echo "🔧 Instalowanie Git Hooks dla higieny commitów..."

# Kolory
GREEN='\033[0;32m'
BLUE='\033[0;34m'
YELLOW='\033[1;33m'
RED='\033[0;31m'
NC='\033[0m'

# Sprawdź czy jesteśmy w repozytorium git
if [ ! -d ".git" ]; then
    echo -e "${RED}❌ BŁĄD: Nie jesteś w repozytorium git!${NC}"
    exit 1
fi

# Utwórz katalog hooks jeśli nie istnieje
if [ ! -d ".git/hooks" ]; then
    mkdir -p .git/hooks
    echo -e "${BLUE}📁 Utworzono katalog .git/hooks${NC}"
fi

# Kopiuj hooki
echo -e "${BLUE}📋 Kopiowanie hooków...${NC}"

hooks=("pre-commit" "commit-msg" "post-commit")

for hook in "${hooks[@]}"; do
    if [ -f ".git-hooks/$hook" ]; then
        cp ".git-hooks/$hook" ".git/hooks/$hook"
        chmod +x ".git/hooks/$hook"
        echo -e "${GREEN}✅ Zainstalowano: $hook${NC}"
    else
        echo -e "${YELLOW}⚠️  Brak pliku: .git-hooks/$hook${NC}"
    fi
done

# Sprawdź czy są wymagane narzędzia
echo -e "${BLUE}🔍 Sprawdzanie wymaganych narzędzi...${NC}"

# Python dla walidacji JSON
if command -v python &> /dev/null; then
    echo -e "${GREEN}✅ Python dostępny${NC}"
else
    echo -e "${YELLOW}⚠️  Python nie znaleziony - walidacja JSON może nie działać${NC}"
fi

# Git
if command -v git &> /dev/null; then
    echo -e "${GREEN}✅ Git dostępny${NC}"
else
    echo -e "${RED}❌ Git nie znaleziony!${NC}"
    exit 1
fi

echo ""
echo -e "${GREEN}🎉 Instalacja zakończona pomyślnie!${NC}"
echo ""
echo -e "${BLUE}📋 Zainstalowane hooki:${NC}"
echo -e "   🛡️  pre-commit   - Kontrola przed commitem"
echo -e "   📝 commit-msg   - Walidacja wiadomości"
echo -e "   🚀 post-commit  - Raportowanie po commicie"
echo ""
echo -e "${YELLOW}💡 Następny commit będzie automatycznie sprawdzony!${NC}"
echo ""
echo -e "${BLUE}🔧 Aby wyłączyć hooki tymczasowo:${NC}"
echo -e "   git commit --no-verify -m \"message\""
echo ""
echo -e "${BLUE}📚 Aby zobaczyć co sprawdzają hooki:${NC}"
echo -e "   cat .git/hooks/pre-commit"
echo ""
