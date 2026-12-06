/* 5.5 / 5.11 — Danh mục, nhà cung cấp, nhân viên và nhập Excel dùng chung. */
window.BloomAdminModules.push(C => {
    const { D, esc, table, modal, toast } = C;
    D.categoryRows.forEach(x => { if (x.status === 'Hiển thị') x.status = 'Hiện'; });
    D.staff.forEach(x => { if (x.role === 'Quản trị viên') x.role = 'SuperAdmin'; if (x.status === 'Đã khóa') x.status = 'Không hoạt động'; });
    C.directories = {
        'danh-muc': { key: 'categoryRows', title: 'Danh mục', noun: 'danh mục', prefix: 'DM', import: true, fields: [['name', 'Tên danh mục', 'text'], ['description', 'Mô tả', 'textarea'], ['status', 'Trạng thái', ['Hiện', 'Ẩn']]] },
        'nha-cung-cap': { key: 'suppliers', title: 'Nhà cung cấp', noun: 'nhà cung cấp', prefix: 'NCC', import: true, fields: [['name', 'Tên nhà cung cấp', 'text'], ['contact', 'Người liên hệ', 'text'], ['phone', 'Số điện thoại', 'tel'], ['email', 'Email', 'email'], ['address', 'Địa chỉ', 'textarea'], ['status', 'Trạng thái', ['Hoạt động', 'Không hoạt động']]] },
        'nhan-vien': { key: 'staff', title: 'Nhân viên', noun: 'nhân viên', prefix: 'NV', fields: [['name', 'Họ tên', 'text'], ['email', 'Email', 'email'], ['phone', 'Số điện thoại', 'tel'], ['role', 'Vai trò', ['Admin', 'SuperAdmin']], ['status', 'Trạng thái', ['Hoạt động', 'Không hoạt động']]] }
    };
    const allowed = () => C.key !== 'nhan-vien' || C.role === 'SuperAdmin';
    C.directoryActions = x => C.iconButton('directory-edit', 'Chỉnh sửa ' + C.directories[C.key].noun, 'edit', C.attr(x.id))
        + (C.key === 'danh-muc' ? C.iconButton('directory-delete', 'Xóa danh mục', 'trash', C.attr(x.id), 'danger') : '')
        + (C.key === 'nhan-vien' ? C.iconButton('employee-toggle', x.status === 'Hoạt động' ? 'Khóa nhân viên' : 'Mở khóa nhân viên', 'shield', C.attr(x.id)) : '');
    Object.keys(C.directories).forEach(key => C.pages[key] = () => {
        const config = C.directories[key], f = C.state().filters;
        const rows = D[config.key].filter(x => C.matches(x.id + ' ' + x.name, f.q) && (!f.status || x.status === f.status) && (!f.phone || C.matches(x.phone, f.phone)) && (!f.address || C.matches(x.address, f.address)) && (!f.role || x.role === f.role));
        const visible = C.slice(rows), actions = x => `<div class="table-actions">${C.directoryActions(x)}</div>`;
        let headers, cells;
        if (key === 'danh-muc') { headers = ['Mã danh mục', 'Tên danh mục', 'Mô tả', 'Số sách', 'Trạng thái', 'Thao tác']; cells = x => [esc(x.id), esc(x.name), esc(x.description), D.books.filter(b => b.categoryNames.includes(x.name)).length, C.tag(x.status), actions(x)]; }
        if (key === 'nha-cung-cap') { headers = ['Mã NCC', 'Nhà cung cấp', 'Người liên hệ', 'Số điện thoại', 'Email', 'Địa chỉ', 'Trạng thái', 'Thao tác']; cells = x => [esc(x.id), esc(x.name), esc(x.contact), esc(x.phone), esc(x.email), esc(x.address), C.tag(x.status), actions(x)]; }
        if (key === 'nhan-vien') { headers = ['Mã nhân viên', 'Họ tên', 'Email', 'Số điện thoại', 'Vai trò', 'Trạng thái', 'Thao tác']; cells = x => [esc(x.id), esc(x.name), esc(x.email), esc(x.phone), esc(x.role), C.tag(x.status), actions(x)]; }
        C.setExport('Danh sách ' + config.noun, rows.map(x => Object.fromEntries([['Mã', x.id], ...config.fields.map(([k, label]) => [label, x[k]])])));
        return C.heading(config.title, 'Tra cứu và cập nhật thông tin trong một danh sách nhất quán.', C.button('directory-add', 'Thêm ' + config.noun, '', 'primary'))
            + `<section class="table-panel">${C.toolbar('Danh sách ' + config.noun, config.import)}${C.filterBar(C.search('Mã hoặc tên ' + config.noun)
                + C.select('status', 'Trạng thái', key === 'danh-muc' ? ['Hiện', 'Ẩn'] : ['Hoạt động', 'Không hoạt động'])
                + (key === 'nha-cung-cap' ? C.input('phone', 'Số điện thoại') + C.input('address', 'Địa chỉ', 'text', 'placeholder="Phường, thành phố…"') : '')
                + (key === 'nhan-vien' ? C.select('role', 'Vai trò', ['Admin', 'SuperAdmin']) : ''))}${table(headers, visible.map(x => `<tr>${cells(x).map(v => `<td>${v}</td>`).join('')}</tr>`))}${C.pagination(rows.length)}</section>`;
    });
    C.directoryForm = id => {
        if (!allowed()) return;
        const config = C.directories[C.key], x = D[config.key].find(x => x.id === id) || {};
        modal((id ? 'Chỉnh sửa ' : 'Thêm ') + config.noun, `<form id="admin-directory-form" data-id="${esc(id || '')}"><div class="form-grid">${config.fields.map(([k, label, type]) => C.field(k, label + ' *', Array.isArray(type) ? `<select name="${k}">${type.map(v => C.opt(v, v, x[k] || type[0])).join('')}</select>` : type === 'textarea' ? `<textarea name="${k}" required rows="3" maxlength="1000">${esc(x[k] || '')}</textarea>` : `<input name="${k}" type="${type}" value="${esc(x[k] || '')}" ${type === 'tel' ? 'pattern="[0-9]{10,11}" title="Số điện thoại gồm 10–11 chữ số"' : ''} required maxlength="160"/>`, type === 'textarea' ? 'full' : '')).join('')}</div>${C.formFooter()}</form>`);
    };
    C.actions['directory-add'] = () => C.directoryForm();
    C.actions['directory-edit'] = el => C.directoryForm(el.dataset.id);
});
