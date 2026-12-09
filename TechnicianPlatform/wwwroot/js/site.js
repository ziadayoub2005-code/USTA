// Usta: theme switch (Light / Dark) and icons.
// The theme is kept in the browser (localStorage) and applied in <head> before the page paints.
(function () {
    function setTheme(theme) {
        document.documentElement.setAttribute('data-theme', theme);
        try { localStorage.setItem('taska_theme', theme); } catch (e) { /* storage blocked: keep for this page only */ }
    }

    document.addEventListener('click', function (event) {
        var toggle = event.target.closest('[data-theme-toggle]');
        if (!toggle) return;
        var current = document.documentElement.getAttribute('data-theme') === 'dark' ? 'dark' : 'light';
        setTheme(current === 'dark' ? 'light' : 'dark');
    });

    document.addEventListener('DOMContentLoaded', function () {
        if (window.lucide) window.lucide.createIcons();
    });

    // Work photos and documents: a photo is made smaller in the browser before upload (max 1280 px, JPEG),
    // so it stays under the 1 MB limit. A PDF is sent as it is. The server checks the size again.
    var MaxSide = 1280, Quality = 0.7;
    document.addEventListener('change', function (event) {
        var input = event.target;
        if (!input.matches || !input.matches('input[type=file][data-shrink-image]')) return;
        var file = input.files && input.files[0];
        if (!file || !/^image\/(jpeg|png|webp)$/.test(file.type) || !window.DataTransfer) return;

        var image = new Image();
        var url = URL.createObjectURL(file);
        input.dataset.busy = '1';
        image.onload = function () {
            var scale = Math.min(1, MaxSide / Math.max(image.width, image.height));
            var canvas = document.createElement('canvas');
            canvas.width = Math.round(image.width * scale);
            canvas.height = Math.round(image.height * scale);
            var ctx = canvas.getContext('2d');
            ctx.fillStyle = '#fff'; // a transparent PNG gets a white background in JPEG
            ctx.fillRect(0, 0, canvas.width, canvas.height);
            ctx.drawImage(image, 0, 0, canvas.width, canvas.height);
            URL.revokeObjectURL(url);
            canvas.toBlob(function (blob) {
                if (blob && blob.size < file.size) {
                    var name = file.name.replace(/\.[^.]+$/, '') + '.jpg';
                    var list = new DataTransfer();
                    list.items.add(new File([blob], name, { type: 'image/jpeg' }));
                    input.files = list.files;
                }
                delete input.dataset.busy;
            }, 'image/jpeg', Quality);
        };
        image.onerror = function () { URL.revokeObjectURL(url); delete input.dataset.busy; };
        image.src = url;
    });

    // Do not send the form while a photo is still being made smaller.
    document.addEventListener('submit', function (event) {
        if (event.target.querySelector && event.target.querySelector('input[data-busy]')) event.preventDefault();
    }, true);
})();
