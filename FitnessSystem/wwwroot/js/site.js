// ========================================
// FITNESS SYSTEM - ГЛОБАЛЬНЫЙ JAVASCRIPT
// ========================================

// === ИНИЦИАЛИЗАЦИЯ AOS (ANIMATE ON SCROLL) ===
document.addEventListener('DOMContentLoaded', function() {
    // Инициализация AOS с настройками
    if (typeof AOS !== 'undefined') {
        AOS.init({
            duration: 800,        // Длительность анимации (мс)
            easing: 'ease-in-out', // Тип плавности
            once: true,            // Анимация проигрывается только один раз
            offset: 100,           // Отступ от низа экрана для начала анимации
            delay: 0,              // Задержка перед началом
            anchorPlacement: 'top-bottom' // Позиция якоря
        });
    }
});

// === ВСПОМОГАТЕЛЬНЫЕ ФУНКЦИИ ===

// Показ toast-уведомлений (глобальная функция)
window.showToast = function(message, type = 'success') {
    const toastEl = document.getElementById('ajaxToast');
    const toastBody = document.getElementById('ajaxToastBody');
    
    if (!toastEl || !toastBody) return;
    
    toastEl.classList.remove('bg-success', 'bg-danger', 'bg-warning', 'bg-info');
    toastEl.classList.add(type === 'success' ? 'bg-success' : 
                         type === 'danger' ? 'bg-danger' : 
                         type === 'warning' ? 'bg-warning' : 'bg-info');
    toastBody.textContent = message;
    
    const toast = new bootstrap.Toast(toastEl, { delay: 4000 });
    toast.show();
};

// Плавный скролл к якорям
document.querySelectorAll('a[href^="#"]').forEach(anchor => {
    anchor.addEventListener('click', function (e) {
        e.preventDefault();
        const target = document.querySelector(this.getAttribute('href'));
        if (target) {
            target.scrollIntoView({
                behavior: 'smooth',
                block: 'start'
            });
        }
    });
});

// Добавляем класс active для текущей страницы в навигации
document.addEventListener('DOMContentLoaded', function() {
    const currentUrl = window.location.href;
    document.querySelectorAll('.nav-link').forEach(link => {
        if (link.href === currentUrl) {
            link.classList.add('active');
        }
    });
});

// Анимация появления кнопок при загрузке
document.addEventListener('DOMContentLoaded', function() {
    const buttons = document.querySelectorAll('.btn-gradient');
    buttons.forEach((btn, index) => {
        btn.style.opacity = '0';
        btn.style.transform = 'translateY(20px)';
        setTimeout(() => {
            btn.style.transition = 'all 0.5s ease';
            btn.style.opacity = '1';
            btn.style.transform = 'translateY(0)';
        }, index * 100);
    });
});
