/* Cổng đăng nhập riêng cho nhân viên; quyền vẫn được xác thực tại backend. */
(() => {
  'use strict';
  window.BloomAdminLogin = {create({icon, toast}) {
    let next = '/admin/tong-quan', pending = false;
    function render(params = new URLSearchParams()) {
      document.title = 'Đăng nhập quản trị · Bloom Book Shop';
      const requested = params.get('next') || '';
      next = /^\/admin\/(?!dang-nhap(?:[/?]|$)|login(?:[/?]|$))[^\\\s#]+$/.test(requested) ? requested : '/admin/tong-quan';
      document.querySelector('#admin-login-shell').innerHTML = `
        <section class="admin-login-card" aria-labelledby="admin-login-title">
          <div class="admin-login-brand">${icon('book')}<span>bloom<small>BOOK SHOP · QUẢN TRỊ</small></span></div>
          <span class="admin-login-eyebrow">KHÔNG GIAN LÀM VIỆC</span>
          <h1 id="admin-login-title">Đăng nhập quản trị</h1>
          <p class="admin-login-intro">Chào mừng bạn trở lại. Đăng nhập để quản lý nhà sách.</p>
          <form id="admin-login-form">
            <label for="admin-user-name">Tên đăng nhập</label>
            <input id="admin-user-name" name="userName" required maxlength="50" autocomplete="username" placeholder="Nhập tên đăng nhập" />
            <label for="admin-password">Mật khẩu</label>
            <input id="admin-password" name="password" type="password" required autocomplete="current-password" placeholder="Nhập mật khẩu" />
            <p class="admin-login-error" role="alert" hidden></p>
            <button type="submit">Đăng nhập quản trị</button>
          </form>
          <a class="admin-login-back" href="#/">← Về cửa hàng Bloom</a>
        </section>
        <p class="admin-login-note">Bloom Book Shop · Dành cho nhân viên được cấp quyền</p>`;
    }
    function onSubmit(event) {
      const form = event.target;
      if (form.id !== 'admin-login-form') return false;
      event.preventDefault();
      if (pending || !form.reportValidity()) return true;
      const values = Object.fromEntries(new FormData(form)), destination = next;
      const button = form.querySelector('button[type="submit"]'), errorBox = form.querySelector('[role="alert"]');
      pending = true; button.disabled = true; button.textContent = 'Đang đăng nhập…';
      form.setAttribute('aria-busy', 'true'); errorBox.hidden = true;
      Promise.resolve().then(() => window.BloomRemote.login(values.userName, values.password, true)).then(result => {
        if (!['Admin', 'SuperAdmin'].includes(result.role)) throw new Error('Tài khoản không có quyền quản trị.');
        if (!form.isConnected) return;
        form.reset(); location.hash = destination; toast('Đăng nhập quản trị thành công.');
      }).catch(error => {
        if (!form.isConnected) return;
        errorBox.textContent = error.message || 'Chưa đăng nhập được. Vui lòng thử lại.'; errorBox.hidden = false;
      }).finally(() => {
        pending = false; button.disabled = false; button.textContent = 'Đăng nhập quản trị'; form.removeAttribute('aria-busy');
      });
      return true;
    }
    return {render, onSubmit};
  }};
})();
