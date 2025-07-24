// Pokazuje lub ukrywa globalny loader
window.showLoader = function() {
    document.getElementById('globalLoader').classList.remove('hidden');
};
window.hideLoader = function() {
    document.getElementById('globalLoader').classList.add('hidden');
};

// Automatyczne wykrywanie motywu systemowego
(function() {
    if (!localStorage.getItem('theme')) {
        const prefersDark = window.matchMedia('(prefers-color-scheme: dark)').matches;
        setTheme(prefersDark ? 'dark' : 'light');
    }
    // Nasłuchiwanie zmiany motywu systemowego
    window.matchMedia('(prefers-color-scheme: dark)').addEventListener('change', e => {
        if (!localStorage.getItem('theme')) {
            setTheme(e.matches ? 'dark' : 'light');
        }
    });
})();
