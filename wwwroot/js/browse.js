// Browse Courses JavaScript
(function() {
    'use strict';

    // Initialize
    document.addEventListener('DOMContentLoaded', function() {
        initializeFilters();
        initializeWishlist();
        initializeSearch();
        initializeAnimations();
    });

    // Sidebar toggle
    function toggleSidebar() {
        const sidebar = document.getElementById('filtersSidebar');
        if (sidebar) {
            sidebar.classList.toggle('open');
        }
    }

    window.toggleSidebar = toggleSidebar;

    // Filter functionality
    function initializeFilters() {
        const filterSelects = document.querySelectorAll('#categoryFilter, #levelFilter, #sortFilter');
        
        filterSelects.forEach(select => {
            select.addEventListener('change', function() {
                applyFilters();
            });
        });

        const filterCheckboxes = document.querySelectorAll('.filter-checkbox input[type="checkbox"]');
        filterCheckboxes.forEach(checkbox => {
            checkbox.addEventListener('change', function() {
                applyFilters();
            });
        });
    }

    function applyFilters() {
        const search = document.getElementById('searchInput')?.value || '';
        const category = document.getElementById('categoryFilter')?.value || 'All';
        const level = document.getElementById('levelFilter')?.value || 'All';
        const sortBy = document.getElementById('sortFilter')?.value || 'popular';

        const url = new URL(window.location.href);
        url.searchParams.set('search', search);
        url.searchParams.set('category', category);
        url.searchParams.set('level', level);
        url.searchParams.set('sortBy', sortBy);
        url.searchParams.set('page', '1');

        window.location.href = url.toString();
    }

    function resetFilters() {
        window.location.href = window.location.pathname;
    }

    window.resetFilters = resetFilters;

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

        // Load wishlist state
        loadWishlistState();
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

    // Search functionality
    function initializeSearch() {
        const searchInput = document.getElementById('searchInput');
        let searchTimeout;

        if (searchInput) {
            // Debounced search (optional - can be enabled for real-time search)
            // searchInput.addEventListener('input', function() {
            //     clearTimeout(searchTimeout);
            //     searchTimeout = setTimeout(() => {
            //         applyFilters();
            //     }, 500);
            // });

            // Enter key to search
            searchInput.addEventListener('keypress', function(e) {
                if (e.key === 'Enter') {
                    e.preventDefault();
                    applyFilters();
                }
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

        const animatedElements = document.querySelectorAll('.course-card-browse, .category-card, .instructor-card');
        animatedElements.forEach(el => {
            el.style.opacity = '0';
            el.style.transform = 'translateY(20px)';
            el.style.transition = 'opacity 0.6s ease, transform 0.6s ease';
            observer.observe(el);
        });
    }

    // Notification system
    function showNotification(message, type = 'info') {
        const existing = document.querySelector('.browse-notification');
        if (existing) {
            existing.remove();
        }

        const notification = document.createElement('div');
        notification.className = `browse-notification notification-${type}`;
        notification.innerHTML = `
            <div class="notification-content">
                <span>${message}</span>
                <button class="notification-close" onclick="this.parentElement.parentElement.remove()">×</button>
            </div>
        `;

        if (!document.querySelector('#browse-notification-styles')) {
            const style = document.createElement('style');
            style.id = 'browse-notification-styles';
            style.textContent = `
                .browse-notification {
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

        setTimeout(() => {
            if (notification.parentElement) {
                notification.style.animation = 'slideIn 0.3s ease reverse';
                setTimeout(() => notification.remove(), 300);
            }
        }, 3000);
    }

    // Close sidebar when clicking outside (mobile)
    document.addEventListener('click', function(e) {
        const sidebar = document.getElementById('filtersSidebar');
        const toggleBtn = document.querySelector('.btn-toggle-filters');
        
        if (sidebar && sidebar.classList.contains('open')) {
            if (!sidebar.contains(e.target) && !toggleBtn?.contains(e.target)) {
                sidebar.classList.remove('open');
            }
        }
    });

    // Course card click tracking
    document.querySelectorAll('.course-card-browse').forEach(card => {
        card.addEventListener('click', function(e) {
            if (e.target.closest('button, a, form')) {
                return;
            }
            
            const courseTitle = this.querySelector('.course-title')?.textContent;
            if (courseTitle) {
                console.log('Course viewed:', courseTitle);
            }
        });
    });

})();
