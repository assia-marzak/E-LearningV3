// Student Dashboard JavaScript
(function() {
    'use strict';

    // Initialize
    document.addEventListener('DOMContentLoaded', function() {
        initializeWishlist();
        initializeTooltips();
        initializeAnimations();
    });

    // Wishlist functionality
    function initializeWishlist() {
        const wishlistButtons = document.querySelectorAll('.course-wishlist-btn');
        
        wishlistButtons.forEach(btn => {
            btn.addEventListener('click', function(e) {
                e.preventDefault();
                e.stopPropagation();
                
                const courseId = this.dataset.courseId;
                const isActive = this.classList.contains('active');
                
                if (isActive) {
                    this.classList.remove('active');
                    removeFromWishlist(courseId);
                    showNotification('Removed from wishlist', 'info');
                } else {
                    this.classList.add('active');
                    addToWishlist(courseId);
                    showNotification('Added to wishlist', 'success');
                }
            });
        });
    }

    function addToWishlist(courseId) {
        let wishlist = JSON.parse(localStorage.getItem('wishlist') || '[]');
        if (!wishlist.includes(courseId)) {
            wishlist.push(courseId);
            localStorage.setItem('wishlist', JSON.stringify(wishlist));
        }
    }

    function removeFromWishlist(courseId) {
        let wishlist = JSON.parse(localStorage.getItem('wishlist') || '[]');
        wishlist = wishlist.filter(id => id !== courseId);
        localStorage.setItem('wishlist', JSON.stringify(wishlist));
    }

    // Load wishlist state on page load
    function loadWishlistState() {
        const wishlist = JSON.parse(localStorage.getItem('wishlist') || '[]');
        const wishlistButtons = document.querySelectorAll('.course-wishlist-btn');
        
        wishlistButtons.forEach(btn => {
            const courseId = btn.dataset.courseId;
            if (wishlist.includes(courseId)) {
                btn.classList.add('active');
            }
        });
    }

    // Initialize tooltips (if using Bootstrap)
    function initializeTooltips() {
        if (typeof bootstrap !== 'undefined') {
            const tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
            tooltipTriggerList.map(function (tooltipTriggerEl) {
                return new bootstrap.Tooltip(tooltipTriggerEl);
            });
        }
    }

    // Scroll animations
    function initializeAnimations() {
        const observerOptions = {
            threshold: 0.1,
            rootMargin: '0px 0px -50px 0px'
        };

        const observer = new IntersectionObserver(function(entries) {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    entry.target.style.opacity = '1';
                    entry.target.style.transform = 'translateY(0)';
                }
            });
        }, observerOptions);

        const animatedElements = document.querySelectorAll('.course-card, .learning-path-card, .stat-card');
        animatedElements.forEach(el => {
            el.style.opacity = '0';
            el.style.transform = 'translateY(20px)';
            el.style.transition = 'opacity 0.6s ease, transform 0.6s ease';
            observer.observe(el);
        });
    }

    // Notification system
    function showNotification(message, type = 'info') {
        // Remove existing notifications
        const existing = document.querySelector('.dashboard-notification');
        if (existing) {
            existing.remove();
        }

        const notification = document.createElement('div');
        notification.className = `dashboard-notification notification-${type}`;
        notification.innerHTML = `
            <div class="notification-content">
                <span>${message}</span>
                <button class="notification-close" onclick="this.parentElement.parentElement.remove()">×</button>
            </div>
        `;

        // Add styles if not already added
        if (!document.querySelector('#notification-styles')) {
            const style = document.createElement('style');
            style.id = 'notification-styles';
            style.textContent = `
                .dashboard-notification {
                    position: fixed;
                    top: 20px;
                    right: 20px;
                    background: white;
                    padding: 1rem 1.5rem;
                    border-radius: 8px;
                    box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
                    z-index: 9999;
                    animation: slideIn 0.3s ease;
                }
                .notification-success {
                    border-left: 4px solid #10b981;
                }
                .notification-info {
                    border-left: 4px solid #0d6efd;
                }
                .notification-content {
                    display: flex;
                    align-items: center;
                    gap: 1rem;
                }
                .notification-close {
                    background: none;
                    border: none;
                    font-size: 1.5rem;
                    cursor: pointer;
                    color: #6b7280;
                    line-height: 1;
                }
                .notification-close:hover {
                    color: #0b1220;
                }
                @keyframes slideIn {
                    from {
                        transform: translateX(100%);
                        opacity: 0;
                    }
                    to {
                        transform: translateX(0);
                        opacity: 1;
                    }
                }
            `;
            document.head.appendChild(style);
        }

        document.body.appendChild(notification);

        // Auto remove after 3 seconds
        setTimeout(() => {
            if (notification.parentElement) {
                notification.style.animation = 'slideIn 0.3s ease reverse';
                setTimeout(() => notification.remove(), 300);
            }
        }, 3000);
    }

    // Load wishlist state on initialization
    loadWishlistState();

    // Smooth scroll for anchor links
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

    // Course card click tracking (for analytics)
    document.querySelectorAll('.course-card').forEach(card => {
        card.addEventListener('click', function(e) {
            // Don't track if clicking on buttons or links
            if (e.target.closest('button, a, form')) {
                return;
            }
            
            const courseTitle = this.querySelector('.course-title')?.textContent;
            if (courseTitle) {
                console.log('Course viewed:', courseTitle);
                // Here you could send analytics data
            }
        });
    });

})();
