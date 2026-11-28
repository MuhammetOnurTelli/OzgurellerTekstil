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
window.addEventListener('scroll', function () {
    document.querySelector('.navbar')?.classList.toggle('kucuk', window.scrollY > 20);
});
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
const yukariBtn = document.getElementById('yukari-cik');
if (yukariBtn) {
    window.addEventListener('scroll', function () {
        yukariBtn.classList.toggle('gorunur', window.scrollY > 300);
    });
    yukariBtn.addEventListener('click', function () {
        window.scrollTo({ top: 0, behavior: 'smooth' });
    });
}