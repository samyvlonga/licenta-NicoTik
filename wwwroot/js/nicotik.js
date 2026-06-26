
document.addEventListener('DOMContentLoaded', function () {

    // animatie countere 
    const statNums = document.querySelectorAll('.stat-num');

    if (statNums.length > 0 && 'IntersectionObserver' in window) {
        const observer = new IntersectionObserver(function (entries) {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    animateCounter(entry.target);
                    observer.unobserve(entry.target);
                }
            });
        }, { threshold: 0.5 });

        statNums.forEach(el => observer.observe(el));
    }

    function animateCounter(el) {
        const textOriginal = el.textContent;
        const num = parseInt(textOriginal.replace(/\D/g, ''));
        const suffix = textOriginal.replace(/[\d]/g, '');

        if (isNaN(num)) return;

        let start = 0;
        const duration = 1500;
        const step = (timestamp) => {
            if (!step.startTime) step.startTime = timestamp;
            const progress = Math.min((timestamp - step.startTime) / duration, 1);
            const eased = 1 - Math.pow(1 - progress, 3);
            el.textContent = Math.floor(eased * num) + suffix;
            if (progress < 1) requestAnimationFrame(step);
        };
        requestAnimationFrame(step);
    }

    // navbar scroll 
    const navbar = document.querySelector('.navbar-nicotik');
    if (navbar) {
        window.addEventListener('scroll', function () {
            if (window.scrollY > 20) {
                navbar.style.boxShadow = '0 4px 20px rgba(0,0,0,0.4)';
            } else {
                navbar.style.boxShadow = '0 2px 10px rgba(0,0,0,0.3)';
            }
        });
    }

    // smooth scroll
    document.querySelectorAll('a[href^="#"]').forEach(anchor => {
        anchor.addEventListener('click', function (e) {
            const target = document.querySelector(this.getAttribute('href'));
            if (target) {
                e.preventDefault();
                target.scrollIntoView({ behavior: 'smooth', block: 'start' });
            }
        });
    });

    // fade in la scroll
    const fadeEls = document.querySelectorAll('.service-card, .work-card, .testi-card, .step-card');

    if ('IntersectionObserver' in window && fadeEls.length > 0) {
        fadeEls.forEach(el => {
            el.style.opacity = '0';
            el.style.transform = 'translateY(20px)';
            el.style.transition = 'opacity 0.5s ease, transform 0.5s ease';
        });

        const fadeObserver = new IntersectionObserver(function (entries) {
            entries.forEach((entry, idx) => {
                if (entry.isIntersecting) {
                    setTimeout(() => {
                        entry.target.style.opacity = '1';
                        entry.target.style.transform = 'translateY(0)';
                    }, idx * 80);
                    fadeObserver.unobserve(entry.target);
                }
            });
        }, { threshold: 0.1 });

        fadeEls.forEach(el => fadeObserver.observe(el));
    }

    // conf alerti
    const alerts = document.querySelectorAll('.alert-success-nt');
    alerts.forEach(alert => {
        setTimeout(() => {
            alert.style.transition = 'opacity 0.5s ease';
            alert.style.opacity = '0';
            setTimeout(() => alert.remove(), 500);
        }, 5000);
    });

    // validare formular client
    const gdprCheck = document.getElementById('gdpr');
    const submitBtn = document.querySelector('.btn-submit-nt');

    if (gdprCheck && submitBtn) {
        const checkGdpr = () => {
            submitBtn.disabled = !gdprCheck.checked;
            submitBtn.style.opacity = gdprCheck.checked ? '1' : '0.6';
        };
        checkGdpr();
        gdprCheck.addEventListener('change', checkGdpr);
    }

    // telefon nr 
    const telInputs = document.querySelectorAll('input[type="tel"]');
    telInputs.forEach(input => {
        input.addEventListener('input', function () {
            // Permite doar cifre, +, spații, -
            this.value = this.value.replace(/[^\d\s+\-()]/g, '');
        });
    });

});
