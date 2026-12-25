/**
 * MOTO-SHOP CART, QUICK VIEW & MINI-CART DRAWER HANDLER
 */

const CartUI = {
    showToast(message, icon = 'success') {
        const container = document.getElementById('toastContainer');
        if (!container) return;

        const colorMap = { success: '#22c55e', error: '#ef4444', warning: '#f59e0b', info: '#3b82f6' };
        const iconMap  = { success: 'bx-check-circle', error: 'bx-error-circle', warning: 'bx-error', info: 'bx-info-circle' };
        const bg       = colorMap[icon] || colorMap.success;
        const ic       = iconMap[icon]  || iconMap.success;

        const el = document.createElement('div');
        el.style.cssText = `background:${bg};color:#fff;border-radius:12px;padding:12px 16px;display:flex;align-items:center;gap:10px;min-width:260px;max-width:340px;box-shadow:0 8px 24px rgba(0,0,0,0.18);animation:fadeInRight .35s ease forwards;font-size:14px;font-weight:600;pointer-events:auto;`;
        el.innerHTML = `<i class="bx ${ic}" style="font-size:20px;flex-shrink:0"></i><span style="flex:1">${message}</span><button onclick="this.parentElement.remove()" style="background:none;border:none;color:#fff;cursor:pointer;padding:0;line-height:1;opacity:.7;font-size:18px">&times;</button>`;
        container.appendChild(el);

        setTimeout(() => {
            el.style.transition = 'opacity .3s';
            el.style.opacity = '0';
            setTimeout(() => el.remove(), 300);
        }, 3000);
    },

    formatVnd(val) {
        return Number(val || 0).toLocaleString('vi-VN') + 'đ';
    }
};

const CartApi = {
    getBaseUrl(path) {
        const base = window.location.origin;
        return path.startsWith('/') ? base + path : base + '/' + path;
    },

    async addToCart(variantId, quantity = 1) {
        const url = this.getBaseUrl('/Cart/AddToCart');
        const formData = new FormData();
        formData.append('variantId', variantId);
        formData.append('quantity', quantity);

        try {
            const response = await fetch(url, { method: 'POST', body: formData });
            if (response.status === 400) {
                return { success: false, message: 'Lỗi xác thực bảo mật. Vui lòng F5 trang.' };
            }
            if (!response.ok) {
                return { success: false, message: 'Lỗi máy chủ: ' + response.status };
            }
            return await response.json();
        } catch (error) {
            console.error('API Error:', error);
            return { success: false, message: 'Không thể kết nối đến máy chủ.' };
        }
    },

    async updateQuantity(variantId, quantity) {
        const formData = new FormData();
        formData.append('variantId', variantId);
        formData.append('quantity', quantity);
        const res = await fetch(this.getBaseUrl('/Cart/UpdateQuantity'), { method: 'POST', body: formData });
        return await res.json();
    },

    async removeItem(variantId) {
        const formData = new FormData();
        formData.append('variantId', variantId);
        const res = await fetch(this.getBaseUrl('/Cart/RemoveFromCart'), { method: 'POST', body: formData });
        return await res.json();
    },

    async updateCartBadge() {
        const url = this.getBaseUrl('/Cart/GetCartCount');
        try {
            const res = await fetch(url);
            const count = await res.json();
            const badge = document.getElementById('cartBadge');
            if (badge) {
                badge.textContent = count;
                badge.style.display = count > 0 ? 'block' : 'none';
            }
            const hdrCount = document.getElementById('miniCartHeaderCount');
            if (hdrCount) hdrCount.textContent = count;
        } catch (e) { }
    }
};

function escapeHtml(str) {
    return String(str ?? '').replace(/[&<>"']/g, m => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[m]));
}

async function refreshMiniCartDrawer() {
    const body = document.getElementById('miniCartBody');
    const footer = document.getElementById('miniCartFooter');
    const totalEl = document.getElementById('miniCartTotal');
    const countEl = document.getElementById('miniCartHeaderCount');
    if (!body) return;

    try {
        const res = await fetch('/Cart/GetMiniCart');
        const data = await res.json();
        if (countEl) countEl.textContent = data.count || 0;

        if (!data.items || data.items.length === 0) {
            body.innerHTML = `
                <div class="text-center py-5 my-auto">
                    <i class='bx bx-cart text-muted' style="font-size: 54px;"></i>
                    <p class="fw-bold text-dark mt-3 mb-1">Giỏ hàng đang trống</p>
                    <p class="text-muted small mb-3">Hãy chọn phụ tùng yêu thích để thêm vào giỏ nhé!</p>
                    <a href="/Product" class="btn btn-danger rounded-pill px-4 btn-sm fw-bold">Khám phá sản phẩm</a>
                </div>`;
            if (footer) footer.style.display = 'none';
            return;
        }

        body.innerHTML = `<div class="d-flex flex-column gap-2">` + data.items.map(item => `
            <div class="mc-item">
                <img src="${escapeHtml(item.imageUrl)}" alt="${escapeHtml(item.productName)}" class="mc-thumb" onerror="this.src='/assets/img/elements/18.jpg'">
                <div class="mc-info">
                    <div class="mc-title">${escapeHtml(item.productName)}</div>
                    <div class="mc-variant">${escapeHtml(item.variantName)}</div>
                    <div class="d-flex align-items-center justify-content-between mt-2">
                        <span class="mc-price">${CartUI.formatVnd(item.price)}</span>
                        <div class="mc-qty">
                            <button type="button" onclick="miniCartStep(${item.productVariantId}, ${item.quantity - 1})">-</button>
                            <span>${item.quantity}</span>
                            <button type="button" onclick="miniCartStep(${item.productVariantId}, ${item.quantity + 1})" ${item.quantity >= item.stockQuantity ? 'disabled' : ''}>+</button>
                        </div>
                    </div>
                </div>
                <button type="button" class="mc-del" onclick="miniCartRemove(${item.productVariantId})" title="Xóa">
                    <i class='bx bx-trash'></i>
                </button>
            </div>
        `).join('') + `</div>`;

        if (totalEl) totalEl.textContent = CartUI.formatVnd(data.total);
        if (footer) footer.style.display = 'block';
    } catch (e) {
        body.innerHTML = '<div class="text-center text-danger py-4 small">Không tải được giỏ hàng.</div>';
    }
}

function openMiniCartDrawer(event) {
    if (window.location.pathname.toLowerCase().startsWith('/cart')) {
        return true;
    }
    const el = document.getElementById('miniCartDrawer');
    if (!el || typeof bootstrap === 'undefined') return true;

    if (event) event.preventDefault();
    refreshMiniCartDrawer();
    bootstrap.Offcanvas.getOrCreateInstance(el).show();
    return false;
}

async function miniCartStep(variantId, nextQty) {
    if (nextQty <= 0) {
        await miniCartRemove(variantId);
        return;
    }
    const res = await CartApi.updateQuantity(variantId, nextQty);
    if (res.success) {
        await CartApi.updateCartBadge();
        await refreshMiniCartDrawer();
    } else {
        CartUI.showToast('Số lượng vượt quá tồn kho.', 'warning');
    }
}

async function miniCartRemove(variantId) {
    const res = await CartApi.removeItem(variantId);
    if (res.success) {
        await CartApi.updateCartBadge();
        await refreshMiniCartDrawer();
    }
}

function stepQuickViewQty(delta, maxStock = 999) {
    const input = document.getElementById('qvQtyInput');
    if (!input) return;
    const val = Math.min(maxStock, Math.max(1, (parseInt(input.value, 10) || 1) + delta));
    input.value = val;
}

async function openQuickView(slug) {
    const modalEl = document.getElementById('quickViewModal');
    const bodyEl = document.getElementById('quickViewBody');
    if (!modalEl || !bodyEl || typeof bootstrap === 'undefined') {
        window.location.href = `/Product/Details?slug=${encodeURIComponent(slug)}`;
        return;
    }

    bodyEl.innerHTML = '<div class="text-center py-5"><div class="spinner-border text-danger" role="status"></div></div>';
    bootstrap.Modal.getOrCreateInstance(modalEl).show();

    try {
        const res = await fetch(`/Product/QuickView?slug=${encodeURIComponent(slug)}`);
        if (!res.ok) throw new Error('Not found');
        bodyEl.innerHTML = await res.text();
    } catch (e) {
        bodyEl.innerHTML = '<div class="text-center text-danger py-4">Không thể tải thông tin sản phẩm.</div>';
    }
}

async function handleAddToCart(variantId, quantity = 1) {
    if (!variantId || variantId === 0) {
        CartUI.showToast('Vui lòng chọn đầy đủ thuộc tính sản phẩm!', 'warning');
        return;
    }

    const btn = window.event?.currentTarget;
    const originalContent = btn ? btn.innerHTML : null;

    if (btn) {
        btn.disabled = true;
        btn.innerHTML = '<i class="bx bx-loader-alt bx-spin"></i>';
    }

    const result = await CartApi.addToCart(variantId, quantity);

    if (btn) {
        btn.disabled = false;
        btn.innerHTML = originalContent;
    }

    if (result.success) {
        await CartApi.updateCartBadge();
        CartUI.showToast(result.message || 'Đã thêm vào giỏ hàng thành công!');

        const qvModal = document.getElementById('quickViewModal');
        if (qvModal && typeof bootstrap !== 'undefined') {
            const inst = bootstrap.Modal.getInstance(qvModal);
            if (inst) inst.hide();
        }
        const drawerEl = document.getElementById('miniCartDrawer');
        if (drawerEl && typeof bootstrap !== 'undefined' && !window.location.pathname.toLowerCase().startsWith('/cart')) {
            await refreshMiniCartDrawer();
            bootstrap.Offcanvas.getOrCreateInstance(drawerEl).show();
        }
    } else {
        if (result.message && result.message.toLowerCase().includes('đăng nhập')) {
            Swal.fire({
                title: 'Yêu cầu đăng nhập',
                text: result.message,
                icon: 'info',
                showCancelButton: true,
                confirmButtonText: 'Đăng nhập ngay',
                cancelButtonText: 'Để sau',
                confirmButtonColor: '#E24B4A'
            }).then((rs) => {
                if (rs.isConfirmed) window.location.href = '/Account/Login?returnUrl=' + encodeURIComponent(window.location.pathname + window.location.search);
            });
        } else {
            CartUI.showToast(result.message || 'Không thể thêm sản phẩm vào giỏ.', 'error');
        }
    }
}

async function handleBuyNow(variantId, quantity = 1) {
    if (!variantId || variantId === 0) {
        CartUI.showToast('Vui lòng chọn đầy đủ thuộc tính sản phẩm!', 'warning');
        return;
    }
    window.location.href = `/Cart/Checkout?variantId=${variantId}&quantity=${quantity}`;
}

document.addEventListener('DOMContentLoaded', () => {
    CartApi.updateCartBadge();
});
