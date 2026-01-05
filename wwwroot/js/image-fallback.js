/**
 * Image Fallback Handler
 * Gère les erreurs d'images et remplace par des placeholders SVG appropriés
 */
(function() {
    'use strict';

    // Mapping des catégories de cours vers des couleurs et icônes
    const categoryMap = {
        'python': { color: '#3776ab', icon: '🐍', gradient: ['#3776ab', '#ffd43b'] },
        'design': { color: '#ff6b6b', icon: '🎨', gradient: ['#ff6b6b', '#ffa500'] },
        'ux': { color: '#9b59b6', icon: '✨', gradient: ['#9b59b6', '#e74c3c'] },
        'data': { color: '#3498db', icon: '📊', gradient: ['#3498db', '#2ecc71'] },
        'science': { color: '#3498db', icon: '📊', gradient: ['#3498db', '#2ecc71'] },
        'machine': { color: '#e74c3c', icon: '🤖', gradient: ['#e74c3c', '#f39c12'] },
        'learning': { color: '#e74c3c', icon: '🤖', gradient: ['#e74c3c', '#f39c12'] },
        'marketing': { color: '#1abc9c', icon: '📈', gradient: ['#1abc9c', '#16a085'] },
        'react': { color: '#61dafb', icon: '⚛️', gradient: ['#61dafb', '#20232a'] },
        'sql': { color: '#336791', icon: '🗄️', gradient: ['#336791', '#4479a1'] },
        'database': { color: '#336791', icon: '🗄️', gradient: ['#336791', '#4479a1'] },
        'aws': { color: '#ff9900', icon: '☁️', gradient: ['#ff9900', '#232f3e'] },
        'cloud': { color: '#ff9900', icon: '☁️', gradient: ['#ff9900', '#232f3e'] },
        'node': { color: '#339933', icon: '🟢', gradient: ['#339933', '#68a063'] },
        'angular': { color: '#dd0031', icon: '🅰️', gradient: ['#dd0031', '#c3002f'] },
        'docker': { color: '#2496ed', icon: '🐳', gradient: ['#2496ed', '#0db7ed'] },
        'security': { color: '#ff6b35', icon: '🔒', gradient: ['#ff6b35', '#f7931e'] },
        'cyber': { color: '#ff6b35', icon: '🔒', gradient: ['#ff6b35', '#f7931e'] },
        'excel': { color: '#217346', icon: '📊', gradient: ['#217346', '#1e6b3a'] },
        'kotlin': { color: '#7f52ff', icon: '📱', gradient: ['#7f52ff', '#0095d5'] },
        'android': { color: '#3ddc84', icon: '📱', gradient: ['#3ddc84', '#a4c639'] },
        'graphql': { color: '#e10098', icon: '🔷', gradient: ['#e10098', '#f6007b'] },
        'css': { color: '#1572b6', icon: '🎨', gradient: ['#1572b6', '#33a9dc'] },
        'javascript': { color: '#f7df1e', icon: '📜', gradient: ['#f7df1e', '#000000'] },
        'default': { color: '#667eea', icon: '📚', gradient: ['#667eea', '#764ba2'] }
    };

    /**
     * Détecte la catégorie du cours à partir du titre ou de l'alt
     */
    function detectCategory(text) {
        if (!text) return 'default';
        const lowerText = text.toLowerCase();
        
        for (const [key, value] of Object.entries(categoryMap)) {
            if (key !== 'default' && lowerText.includes(key)) {
                return key;
            }
        }
        return 'default';
    }

    /**
     * Génère un SVG de fallback pour une catégorie
     */
    function generateFallbackSVG(category, title) {
        const config = categoryMap[category] || categoryMap['default'];
        const [color1, color2] = config.gradient;
        const icon = config.icon;
        const initials = title ? title.substring(0, 2).toUpperCase() : 'CO';
        
        return `
            <svg width="400" height="250" viewBox="0 0 400 250" xmlns="http://www.w3.org/2000/svg">
                <defs>
                    <linearGradient id="grad-${category}" x1="0%" y1="0%" x2="100%" y2="100%">
                        <stop offset="0%" style="stop-color:${color1};stop-opacity:1" />
                        <stop offset="100%" style="stop-color:${color2};stop-opacity:1" />
                    </linearGradient>
                </defs>
                <rect width="400" height="250" fill="url(#grad-${category})"/>
                <text x="200" y="100" text-anchor="middle" fill="white" font-size="64" font-family="Arial, sans-serif" opacity="0.3">${icon}</text>
                <text x="200" y="160" text-anchor="middle" fill="white" font-size="24" font-weight="bold" font-family="Arial, sans-serif">${initials}</text>
            </svg>
        `.trim();
    }

    /**
     * Convertit un SVG string en data URI
     */
    function svgToDataURI(svg) {
        return 'data:image/svg+xml;base64,' + btoa(unescape(encodeURIComponent(svg)));
    }

    /**
     * Gère l'erreur d'une image
     */
    function handleImageError(img) {
        // Éviter les boucles infinies
        if (img.dataset.fallbackApplied) return;
        img.dataset.fallbackApplied = 'true';

        // Détecter la catégorie
        const altText = img.alt || img.title || '';
        const category = detectCategory(altText);
        
        // Générer le SVG de fallback
        const svg = generateFallbackSVG(category, altText);
        const dataURI = svgToDataURI(svg);
        
        // Appliquer le fallback
        img.src = dataURI;
        img.classList.add('fallback-image');
        
        // Ajouter un attribut pour le debugging
        img.setAttribute('data-fallback-category', category);
    }

    /**
     * Initialise le gestionnaire d'erreurs d'images
     */
    function initImageFallback() {
        // Gérer les images existantes
        const images = document.querySelectorAll('img');
        images.forEach(img => {
            // Si l'image a déjà un onerror, on le préserve mais on ajoute notre handler
            const existingOnError = img.onerror;
            img.onerror = function(e) {
                if (existingOnError) existingOnError.call(this, e);
                handleImageError(this);
            };
            
            // Vérifier si l'image est déjà cassée (si elle n'a pas de src valide)
            if (!img.src || img.src === window.location.href) {
                handleImageError(img);
            }
        });

        // Observer les nouvelles images ajoutées dynamiquement
        if (window.MutationObserver) {
            const observer = new MutationObserver(mutations => {
                mutations.forEach(mutation => {
                    mutation.addedNodes.forEach(node => {
                        if (node.nodeType === 1) { // Element node
                            if (node.tagName === 'IMG') {
                                node.onerror = function() { handleImageError(this); };
                            }
                            // Chercher les images dans les enfants
                            const imgs = node.querySelectorAll && node.querySelectorAll('img');
                            if (imgs) {
                                imgs.forEach(img => {
                                    img.onerror = function() { handleImageError(this); };
                                });
                            }
                        }
                    });
                });
            });

            observer.observe(document.body, {
                childList: true,
                subtree: true
            });
        }
    }

    // Initialiser quand le DOM est prêt
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', initImageFallback);
    } else {
        initImageFallback();
    }

    // Exposer la fonction pour utilisation manuelle si nécessaire
    window.handleImageFallback = handleImageError;
})();
