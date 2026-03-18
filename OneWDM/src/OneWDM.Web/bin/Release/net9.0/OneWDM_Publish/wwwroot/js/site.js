// site.js - OneWDM Global JS
(function () {
    'use strict';

    // ---- Toast Notification System ----
    window.OneWDM = window.OneWDM || {};

    // ── Datetime Formatter ─────────────────────────────────────────────────────
    // Chuẩn format toàn hệ thống:
    //   data-datetime="ISO"  →  HH:mm:ss dd/MM/yyyy  (có giờ + ngày)
    //   data-date="ISO"      →  dd/MM/yyyy
    //   data-time="HH:mm:ss" →  HH:mm:ss (hoặc HH:mm nếu giây = 00)
    const pad = n => String(n).padStart(2, '0');

    OneWDM.fmtDatetime = function(iso) {
        if (!iso) return '';
        const d = new Date(iso);
        if (isNaN(d)) return iso;
        const dd = pad(d.getDate()), mm = pad(d.getMonth()+1), yyyy = d.getFullYear();
        const hh = pad(d.getHours()), mi = pad(d.getMinutes()), ss = pad(d.getSeconds());
        const time = ss !== '00' ? `${hh}:${mi}:${ss}` : `${hh}:${mi}`;
        return `${time} ${dd}/${mm}/${yyyy}`;
    };
    OneWDM.fmtDate = function(iso) {
        if (!iso) return '';
        // Support both full ISO and date-only strings
        const d = new Date(iso.includes('T') ? iso : iso + 'T00:00:00');
        if (isNaN(d)) return iso;
        return `${pad(d.getDate())}/${pad(d.getMonth()+1)}/${d.getFullYear()}`;
    };
    OneWDM.fmtTime = function(t) {
        if (!t) return '';
        // t can be "HH:mm:ss" or "HH:mm"
        const parts = t.split(':');
        if (parts.length >= 3 && parts[2] !== '00')
            return `${pad(parts[0])}:${pad(parts[1])}:${pad(parts[2])}`;
        return `${pad(parts[0])}:${pad(parts[1])}`;
    };

    // Auto-apply on DOMContentLoaded
    document.addEventListener('DOMContentLoaded', function() {
        document.querySelectorAll('[data-datetime]').forEach(el => {
            el.textContent = OneWDM.fmtDatetime(el.getAttribute('data-datetime'));
        });
        document.querySelectorAll('[data-date]').forEach(el => {
            el.textContent = OneWDM.fmtDate(el.getAttribute('data-date'));
        });
        document.querySelectorAll('[data-time]').forEach(el => {
            el.textContent = OneWDM.fmtTime(el.getAttribute('data-time'));
        });
    });
    // ── End Datetime Formatter ───────────────────────────────────────────────


    OneWDM.toast = function (message, type = 'info', duration = 4000) {
        let container = document.getElementById('toast-container-global');
        if (!container) {
            container = document.createElement('div');
            container.id = 'toast-container-global';
            container.className = 'toast-container-custom';
            document.body.appendChild(container);
        }

        const icons = { success: 'fa-check-circle', error: 'fa-times-circle', info: 'fa-info-circle', warning: 'fa-exclamation-triangle' };
        const toast = document.createElement('div');
        toast.className = `toast-item toast-${type}`;
        toast.innerHTML = `<i class="fas ${icons[type] || icons.info}"></i><span>${message}</span><button class="toast-close-btn" onclick="this.parentElement.remove()"><i class="fas fa-times"></i></button>`;
        container.appendChild(toast);

        setTimeout(() => {
            toast.style.animation = 'slideInRight 0.3s ease reverse';
            setTimeout(() => toast.remove(), 300);
        }, duration);
    };

    OneWDM.success = (msg) => OneWDM.toast(msg, 'success');
    OneWDM.error = (msg) => OneWDM.toast(msg, 'error');
    OneWDM.info = (msg) => OneWDM.toast(msg, 'info');
    OneWDM.warning = (msg) => OneWDM.toast(msg, 'warning');

    // ---- Sidebar Toggle ----
    const sidebarToggleBtn = document.getElementById('sidebarToggle');
    const sidebar = document.getElementById('sidebar');
    const mainContent = document.getElementById('mainContent');

    if (sidebarToggleBtn && sidebar) {
        const isMobile = () => window.innerWidth < 993;

        sidebarToggleBtn.addEventListener('click', function () {
            if (isMobile()) {
                sidebar.classList.toggle('mobile-open');
            } else {
                sidebar.classList.toggle('collapsed');
                if (mainContent) mainContent.classList.toggle('sidebar-collapsed');
                localStorage.setItem('sidebarCollapsed', sidebar.classList.contains('collapsed'));
            }
        });

        // Restore state
        if (!isMobile() && localStorage.getItem('sidebarCollapsed') === 'true') {
            sidebar.classList.add('collapsed');
            if (mainContent) mainContent.classList.add('sidebar-collapsed');
        }

        // Close on mobile overlay click
        document.addEventListener('click', function (e) {
            if (isMobile() && sidebar.classList.contains('mobile-open') &&
                !sidebar.contains(e.target) && e.target !== sidebarToggleBtn) {
                sidebar.classList.remove('mobile-open');
            }
        });
    }

    // ---- Active sidebar link ----
    const currentPath = window.location.pathname.toLowerCase();
    document.querySelectorAll('.sidebar-link').forEach(link => {
        const href = link.getAttribute('href');
        if (href && href !== '#' && currentPath.startsWith(href.toLowerCase())) {
            link.classList.add('active');
            // Open parent collapse
            const parentCollapse = link.closest('.sidebar-submenu');
            if (parentCollapse) {
                parentCollapse.classList.add('show');
            }
        }
    });

    // ---- Sidebar submenu toggles ----
    document.querySelectorAll('[data-submenu]').forEach(toggle => {
        toggle.addEventListener('click', function (e) {
            e.preventDefault();
            const targetId = this.getAttribute('data-submenu');
            const target = document.getElementById(targetId);
            if (target) {
                const isOpen = target.classList.contains('show');
                // Close all
                document.querySelectorAll('.sidebar-submenu.show').forEach(m => m.classList.remove('show'));
                document.querySelectorAll('[data-submenu]').forEach(t => t.querySelector('.submenu-arrow')?.classList.remove('rotated'));
                if (!isOpen) {
                    target.classList.add('show');
                    this.querySelector('.submenu-arrow')?.classList.add('rotated');
                }
            }
        });
    });

    // ---- AJAX form helpers ----
    OneWDM.ajax = function (options) {
        const defaults = {
            method: 'POST',
            contentType: 'application/json',
        };
        const settings = Object.assign({}, defaults, options);

        return fetch(settings.url, {
            method: settings.method,
            headers: {
                'Content-Type': settings.contentType,
                'RequestVerificationToken': document.querySelector('[name="__RequestVerificationToken"]')?.value || ''
            },
            body: settings.data ? JSON.stringify(settings.data) : undefined
        }).then(r => r.json());
    };

    // ---- Modal helpers ----
    OneWDM.showModal = function (url, modalId) {
        fetch(url, { headers: { 'X-Requested-With': 'XMLHttpRequest' } })
            .then(r => r.text())
            .then(html => {
                let container = document.getElementById('modal-container');
                if (!container) {
                    container = document.createElement('div');
                    container.id = 'modal-container';
                    document.body.appendChild(container);
                }
                container.innerHTML = html;
                const modalEl = container.querySelector('.modal');
                if (modalEl) {
                    const modal = new bootstrap.Modal(modalEl);
                    modal.show();
                }
            });
    };

    // ---- Auto-dismiss alerts ----
    document.querySelectorAll('.alert-auto-dismiss').forEach(alert => {
        setTimeout(() => {
            const bsAlert = bootstrap.Alert.getInstance(alert);
            if (bsAlert) bsAlert.close();
            else alert.remove();
        }, 5000);
    });

    // ---- Confirm delete ----
    document.querySelectorAll('[data-confirm]').forEach(el => {
        el.addEventListener('click', function (e) {
            const msg = this.getAttribute('data-confirm') || 'Bạn có chắc muốn thực hiện hành động này?';
            if (!confirm(msg)) e.preventDefault();
        });
    });

})();

// ============================================================
// Global modal helpers (used by all CRUD views)
// ============================================================
let _activeModal = null;

// Helper: re-execute <script> tags injected via innerHTML (browser skips them by default)
function _executeScripts(container) {
    container.querySelectorAll('script').forEach(oldScript => {
        const newScript = document.createElement('script');
        // Copy all attributes (e.g. type, src)
        Array.from(oldScript.attributes).forEach(attr =>
            newScript.setAttribute(attr.name, attr.value)
        );
        newScript.textContent = oldScript.textContent;
        oldScript.parentNode.replaceChild(newScript, oldScript);
    });
}

function openModal(url, size) {
    const container = document.getElementById('modal-container');
    if (!container) return;

    fetch(url, { headers: { 'X-Requested-With': 'XMLHttpRequest' } })
        .then(r => r.text())
        .then(html => {
            // Wrap in Bootstrap modal scaffold if not already wrapped
            if (!html.trim().startsWith('<div class="modal')) {
                container.innerHTML = `
                    <div class="modal fade" tabindex="-1">
                        <div class="modal-dialog ${size === 'lg' ? 'modal-lg' : size === 'sm' ? 'modal-sm' : ''}">
                            <div class="modal-content">${html}</div>
                        </div>
                    </div>`;
            } else {
                container.innerHTML = html;
            }
            // IMPORTANT: re-execute scripts (browser skips scripts in innerHTML)
            _executeScripts(container);

            const modalEl = container.querySelector('.modal');
            if (modalEl) {
                _activeModal = new bootstrap.Modal(modalEl);
                _activeModal.show();
            }
        })
        .catch(() => OneWDM.error('Không tải được form'));
}

function closeModal() {
    if (_activeModal) { _activeModal.hide(); _activeModal = null; }
}

/**
 * Submit a modal form via AJAX.
 * On success: close modal + reload page (or redirect).
 * On error:   show toast.
 */
function submitModalForm(form) {
    const fd = new FormData(form);

    // Chỉ append CSRF nếu form chưa có sẵn (tránh gửi 2 lần → 400 AntiForgery error)
    if (!fd.has('__RequestVerificationToken')) {
        const csrf = document.querySelector('input[name="__RequestVerificationToken\"]')?.value
                  || document.querySelector('meta[name="csrf-token"]')?.content;
        if (csrf) fd.append('__RequestVerificationToken', csrf);
    }

    const btn = form.querySelector('[type="submit"]');
    if (btn) { btn.disabled = true; btn.innerHTML = '<i class="fas fa-spinner fa-spin me-1"></i> Đang lưu...'; }

    fetch(form.action, {
        method: 'POST',
        headers: { 'X-Requested-With': 'XMLHttpRequest' },
        body: fd
    })
        .then(async r => {
            const text = await r.text();
            let d;
            try { d = JSON.parse(text); } catch { d = null; }

            if (d && d.success) {
                OneWDM.success(d.message || 'Lưu thành công');
                closeModal();
                setTimeout(() => location.reload(), 600);
            } else if (d) {
                const errMsg = d.message || (Array.isArray(d.errors) ? d.errors.join(', ') : 'Có lỗi xảy ra');
                OneWDM.error(errMsg);
                if (btn) { btn.disabled = false; btn.innerHTML = '<i class="fas fa-save me-1"></i> Lưu'; }
            } else {
                // Server trả HTML (ví dụ: trang lỗi 500)
                OneWDM.error(`Lỗi server (${r.status})`);
                if (btn) { btn.disabled = false; btn.innerHTML = '<i class="fas fa-save me-1"></i> Lưu'; }
            }
        })
        .catch(() => {
            OneWDM.error('Lỗi kết nối máy chủ');
            if (btn) { btn.disabled = false; btn.innerHTML = '<i class="fas fa-save me-1"></i> Lưu'; }
        });
}

// Expose submitModalForm globally so inline form scripts can use it
window.submitModalForm = submitModalForm;
window.openModal = openModal;
window.closeModal = closeModal;

// Global shorthand aliases for toast (used in views as showSuccess(...), showError(...))
window.showSuccess = (msg) => OneWDM.success(msg);
window.showError   = (msg) => OneWDM.error(msg);
window.showInfo    = (msg) => OneWDM.info(msg);
window.showWarning = (msg) => OneWDM.warning(msg);
