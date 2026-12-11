const lightbox = GLightbox({
    loop: true
});

const etandhkide = (() => {
    function enablePopovers() {
        const popoverElements = document.querySelectorAll('[data-bs-toggle="popover"]');
        [...popoverElements].forEach(el => new bootstrap.Popover(el));
    }

    function getState() {
        return JSON.parse(window.localStorage.getItem('site-state'));
    }

    function setState(siteState) {
        window.localStorage.setItem('site-state', JSON.stringify(siteState));
    }

    // Initialize state...

    return { enablePopovers, getState, setState };
})();

