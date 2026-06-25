document.addEventListener('DOMContentLoaded', () => {
    const favoriteBtns = document.querySelectorAll('.favorite-btn');
    const storageKey = 'aish_o_araam_favorites';

    // Load favorites from local storage
    let favorites = JSON.parse(localStorage.getItem(storageKey)) || [];

    // Initialize UI based on stored favorites
    favoriteBtns.forEach(btn => {
        const propertyId = btn.getAttribute('data-property-id');
        if (favorites.includes(propertyId)) {
            btn.classList.add('is-favorited');
        }

        // Add click event listener
        btn.addEventListener('click', (e) => {
            e.preventDefault();
            e.stopPropagation();

            const id = btn.getAttribute('data-property-id');
            const index = favorites.indexOf(id);

            if (index > -1) {
                // Remove from favorites
                favorites.splice(index, 1);
                btn.classList.remove('is-favorited');
                console.log(`Property ${id} removed from favorites`);
            } else {
                // Add to favorites
                favorites.push(id);
                btn.classList.add('is-favorited');
                console.log(`Property ${id} added to favorites`);
            }

            // Save back to local storage
            localStorage.setItem(storageKey, JSON.stringify(favorites));
        });
    });

    // Theme Toggle Logic
    const themeToggle = document.getElementById('theme-toggle-dropdown');
    const currentTheme = localStorage.getItem('theme') || 'light';

    const updateUI = (theme) => {
        const isDark = theme === 'dark';
        const iconClass = isDark ? 'bx bx-sun' : 'bx bx-moon';
        const themeText = isDark ? 'Light Mode' : 'Dark Mode';
        
        if (themeToggle) {
            const icon = themeToggle.querySelector('i');
            const text = themeToggle.querySelector('.theme-text');
            if (icon) icon.className = iconClass;
            if (text) text.innerText = themeText;
        }
        document.documentElement.setAttribute('data-theme', theme);
    };

    if (currentTheme === 'dark') {
        updateUI('dark');
    }

    if (themeToggle) {
        themeToggle.addEventListener('click', (e) => {
            e.preventDefault();
            e.stopPropagation();
            let theme = document.documentElement.getAttribute('data-theme');
            const newTheme = theme === 'dark' ? 'light' : 'dark';
            localStorage.setItem('theme', newTheme);
            updateUI(newTheme);
        });
    }
});
