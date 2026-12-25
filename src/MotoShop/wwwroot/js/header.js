/**
 * MOTO-SHOP FRONTEND HEADER LOGIC
 * Sticky header (zero layout shift) + Live Search Suggestions
 */

window.UI = window.UI || {};
Object.assign(window.UI, {
    toggleSearch: function () {
        const overlay = document.getElementById('searchOverlay');
        const input = document.getElementById('searchOverlayInput');
        if (!overlay) return;

        if (overlay.style.display === 'flex') {
            overlay.style.display = 'none';
            document.body.style.overflow = 'auto';
        } else {
            overlay.style.display = 'flex';
            document.body.style.overflow = 'hidden';
            setTimeout(() => { if (input) input.focus(); }, 100);
        }
    },

    showToast: function (message, type = 'success') {
        if (window.CartUI && typeof window.CartUI.showToast === 'function') {
            window.CartUI.showToast(message, type);
            return;
        }
        let container = document.querySelector('.toast-container');
        if (!container) {
            container = document.createElement('div');
            container.className = 'toast-container';
            document.body.appendChild(container);
        }
        const toast = document.createElement('div');
        toast.className = 'custom-toast';
        const icon = type === 'success' ? 'bx-check-circle' : 'bx-error-circle';
        const title = type === 'success' ? 'Thành công' : 'Thông báo';
        toast.innerHTML = `
            <div class="toast-icon"><i class='bx ${icon}'></i></div>
            <div class="toast-content"><div class="toast-title">${title}</div><div class="toast-message">${message}</div></div>
            <div class="toast-close" onclick="this.parentElement.remove()"><i class='bx bx-x'></i></div>`;
        container.appendChild(toast);
        setTimeout(() => {
            toast.classList.add('hide');
            setTimeout(() => toast.remove(), 400);
        }, 3500);
    }
});

document.addEventListener('DOMContentLoaded', function () {
    const headerWrapper = document.getElementById('mainHeaderWrapper');
    const pageLoader = document.getElementById('pageLoader');
    let isShrunk = false;

    window.addEventListener('load', function () {
        if (pageLoader) {
            pageLoader.style.opacity = '0';
            setTimeout(() => { pageLoader.style.visibility = 'hidden'; }, 350);
        }
    });

    // Sticky shrink without switching to position:fixed (prevents layout jump)
    function handleScroll() {
        if (!headerWrapper) return;
        const currentScroll = window.pageYOffset || document.documentElement.scrollTop;
        if (window.innerWidth >= 992) {
            if (currentScroll > 90 && !isShrunk) {
                headerWrapper.classList.add('header-shrink');
                isShrunk = true;
            } else if (currentScroll < 40 && isShrunk) {
                headerWrapper.classList.remove('header-shrink');
                isShrunk = false;
            }
        } else if (isShrunk) {
            headerWrapper.classList.remove('header-shrink');
            isShrunk = false;
        }
    }

    window.addEventListener('scroll', () => window.requestAnimationFrame(handleScroll), { passive: true });
    window.addEventListener('resize', handleScroll);
    handleScroll();

    // Live Search Suggestions
    const searchInput = document.getElementById('headerSearchInput');
    const dropdown = document.getElementById('liveSearchDropdown');
    const container = document.getElementById('headerSearchContainer');
    let searchTimer = null;

    function esc(str) {
        return String(str ?? '').replace(/[&<>"']/g, m => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[m]));
    }

    if (searchInput && dropdown) {
        searchInput.addEventListener('input', function () {
            const term = this.value.trim();
            clearTimeout(searchTimer);

            if (term.length < 2) {
                dropdown.style.display = 'none';
                dropdown.innerHTML = '';
                return;
            }

            searchTimer = setTimeout(async () => {
                try {
                    const res = await fetch(`/Product/SearchSuggestions?term=${encodeURIComponent(term)}`);
                    if (!res.ok) return;
                    const data = await res.json();

                    const products = data.products || [];
                    const categories = data.categories || [];
                    const brands = data.brands || [];

                    if (!products.length && !categories.length && !brands.length) {
                        dropdown.innerHTML = `<div class="p-3 text-center text-muted small">Không tìm thấy gợi ý cho "<strong>${esc(term)}</strong>"</div>`;
                        dropdown.style.display = 'block';
                        return;
                    }

                    let html = '';
                    if (products.length) {
                        html += `<div class="ls-group-title">Sản phẩm gợi ý</div>`;
                        html += products.map(p => `
                            <a href="/Product/Details?slug=${encodeURIComponent(p.slug || '')}" class="ls-item">
                                <img src="${esc(p.imageUrl || '/assets/img/elements/18.jpg')}" class="ls-thumb" alt="${esc(p.productName)}" onerror="this.src='/assets/img/elements/18.jpg'">
                                <div class="ls-meta">
                                    <div class="ls-name">${esc(p.productName)}</div>
                                    <div class="ls-price">${Number(p.minPrice || 0).toLocaleString('vi-VN')}đ</div>
                                </div>
                            </a>`).join('');
                    }
                    if (categories.length || brands.length) {
                        html += `<div class="ls-chips">`;
                        categories.forEach(c => {
                            html += `<a href="/Product?categoryId=${c.categoryId}" class="ls-chip"><i class='bx bx-category'></i> ${esc(c.categoryName)} (${c.count})</a>`;
                        });
                        brands.forEach(b => {
                            html += `<a href="/Product?brandId=${b.brandId}" class="ls-chip"><i class='bx bx-purchase-tag'></i> ${esc(b.brandName)} (${b.count})</a>`;
                        });
                        html += `</div>`;
                    }
                    html += `<a href="/Product?searchTerm=${encodeURIComponent(term)}" class="ls-view-all">Xem tất cả kết quả cho "${esc(term)}" <i class='bx bx-right-arrow-alt'></i></a>`;

                    dropdown.innerHTML = html;
                    dropdown.style.display = 'block';
                } catch (e) { }
            }, 240);
        });

        searchInput.addEventListener('focus', function () {
            if (dropdown.innerHTML.trim() && this.value.trim().length >= 2) {
                dropdown.style.display = 'block';
            }
        });

        document.addEventListener('click', function (e) {
            if (container && !container.contains(e.target)) {
                dropdown.style.display = 'none';
            }
        });
    }

    document.addEventListener('keydown', function (e) {
        if (e.key === 'Escape') {
            const overlay = document.getElementById('searchOverlay');
            if (overlay && overlay.style.display === 'flex') {
                UI.toggleSearch();
            }
            if (dropdown) dropdown.style.display = 'none';
        }
    });
});
