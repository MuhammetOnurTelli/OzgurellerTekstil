// Kategori kartları kaydırınca sırayla belirsin
document.addEventListener('DOMContentLoaded', function () {
    if (!('IntersectionObserver' in window)) return;

    const gozcu = new IntersectionObserver(function (kayitlar) {
        kayitlar.forEach(function (k) {
            if (k.isIntersecting) {
                k.target.classList.add('gorundu');
                gozcu.unobserve(k.target);
            }
        });
    }, { threshold: 0.15 });

    document.querySelectorAll('#kategoriler > .col').forEach(function (oge, i) {
        oge.classList.add('belirecek');
        oge.style.transitionDelay = (i % 3) * 120 + 'ms';
        gozcu.observe(oge);
    });
});

// Menü kaydırınca küçülsün
window.addEventListener('scroll', function () {
    document.querySelector('.navbar')?.classList.toggle('kucuk', window.scrollY > 20);
});

// Ana sayfa sayacı
document.addEventListener('DOMContentLoaded', function () {
    document.querySelectorAll('.sayac-sayi').forEach(function (el) {
        const hedef = parseInt(el.dataset.hedef, 10) || 0;
        const sure = 1200;
        const basla = performance.now();

        function adim(simdi) {
            const oran = Math.min((simdi - basla) / sure, 1);
            el.textContent = Math.round(hedef * oran);
            if (oran < 1) requestAnimationFrame(adim);
        }
        requestAnimationFrame(adim);
    });
});

// Yukarı çık butonu
const yukariBtn = document.getElementById('yukari-cik');
if (yukariBtn) {
    window.addEventListener('scroll', function () {
        yukariBtn.classList.toggle('gorunur', window.scrollY > 300);
    });
    yukariBtn.addEventListener('click', function () {
        window.scrollTo({ top: 0, behavior: 'smooth' });
    });
}

// Koyu / açık tema anahtarı
(function () {
    const dugme = document.getElementById('tema-dugme');
    if (!dugme) return;
    const kok = document.documentElement;
    const durum = function () {
        dugme.setAttribute('aria-checked', kok.getAttribute('data-bs-theme') === 'dark');
    };
    durum();
    dugme.addEventListener('click', function () {
        const yeni = kok.getAttribute('data-bs-theme') === 'dark' ? 'light' : 'dark';
        kok.setAttribute('data-bs-theme', yeni);
        try { localStorage.setItem('tema', yeni); } catch (e) { }
        durum();
    });
})();

// ===== Görsel cila =====

// Kart görseli imleci takip ederek hafif eğilsin (yalnızca fareli cihazlarda)
document.addEventListener('DOMContentLoaded', function () {
    if (!window.matchMedia('(hover: hover)').matches) return;
    document.querySelectorAll('.kart-tikla').forEach(function (kart) {
        kart.addEventListener('pointermove', function (e) {
            const k = kart.getBoundingClientRect();
            const x = (e.clientX - k.left) / k.width - 0.5;   // -0.5 ile 0.5 arası
            const y = (e.clientY - k.top) / k.height - 0.5;
            kart.style.setProperty('--egim-x', (-y * 6).toFixed(2) + 'deg');
            kart.style.setProperty('--egim-y', (x * 6).toFixed(2) + 'deg');
        });
        kart.addEventListener('pointerleave', function () {
            kart.style.removeProperty('--egim-x');
            kart.style.removeProperty('--egim-y');
        });
    });
});

// Görseller yüklenene kadar parıltılı yer tutucu göster
document.querySelectorAll('img.kart-gorsel').forEach(function (img) {
    if (img.complete) return;
    img.classList.add('yukleniyor');
    const bitti = function () { img.classList.remove('yukleniyor'); };
    img.addEventListener('load', bitti);
    img.addEventListener('error', bitti);
});

// Modaldaki görsele tıklayınca büyüt, tıklayınca ya da Esc ile kapat
(function () {
    const kucuk = document.getElementById('modal-gorsel');
    if (!kucuk) return;
    kucuk.addEventListener('click', function () {
        if (!kucuk.src) return;
        const katman = document.createElement('div');
        katman.className = 'lightbox';
        katman.innerHTML = '<img alt="">';
        katman.firstChild.src = kucuk.src;
        katman.firstChild.alt = kucuk.alt;
        const kapat = function () {
            katman.remove();
            document.removeEventListener('keydown', esc);
        };
        const esc = function (e) { if (e.key === 'Escape') kapat(); };
        katman.addEventListener('click', kapat);
        document.addEventListener('keydown', esc);
        document.body.appendChild(katman);
    });
})();

// Hakkımızda sayfası: bölümler kaydırınca belirsin
document.addEventListener('DOMContentLoaded', function () {
    if (!('IntersectionObserver' in window)) return;
    const gozcu = new IntersectionObserver(function (kayitlar) {
        kayitlar.forEach(function (k) {
            if (k.isIntersecting) {
                k.target.classList.add('gorundu');
                gozcu.unobserve(k.target);
            }
        });
    }, { threshold: 0.15 });
    document.querySelectorAll('.ozellikler > .col, #sss').forEach(function (oge, i) {
        oge.classList.add('belirecek');
        oge.style.transitionDelay = (i % 3) * 120 + 'ms';
        gozcu.observe(oge);
    });
});
