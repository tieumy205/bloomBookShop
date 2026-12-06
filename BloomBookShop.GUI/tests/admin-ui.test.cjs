const {test}=require('node:test'),assert=require('node:assert/strict');
const {runtime,tick}=require('./remote-fixture.cjs');
test('sidebar dùng role từ phiên API, Admin không có Nhân viên',async()=>{
  const f=await runtime('SuperAdmin'),{api}=f.admin();api.render('/admin/tong-quan',new URLSearchParams());assert.match(f.nodes['#admin-nav'].innerHTML,/\/admin\/nhan-vien/);
  f.R.state.role='Admin';api.render('/admin/nhan-vien',new URLSearchParams());assert.doesNotMatch(f.nodes['#admin-nav'].innerHTML,/\/admin\/nhan-vien|\/admin\/tai-khoan/);assert.match(f.nodes['#admin-content'].innerHTML,/không có quyền/);
});
test('dashboard tên thật, tối đa bốn sách sắp hết, điều hướng đúng ID',async()=>{
  const f=await runtime('SuperAdmin'),{api}=f.admin();api.render('/admin/tong-quan',new URLSearchParams());const html=f.nodes['#admin-content'].innerHTML;assert.match(html,/Chào Diệp My/);assert.equal((html.match(/class="low-stock"/g)||[]).length,4);assert.match(html,/data-admin-link="\/admin\/sach\?id=1"/);assert.match(html,/data-admin-link="\/admin\/hoa-don\?id=1"/);
});
test('ISBN trống và lịch sử sổ kho không bị thay bằng số liệu giả',async()=>{
  const f=await runtime('SuperAdmin'),{C}=f.admin();assert.equal(f.R.D.books[0].isbn,'');const rows=C.stockHistory('1');assert.equal(rows.length,1);assert.equal(rows[0].type,'Xuất');assert.equal(rows[0].next,1);
});
test('xóa cần confirm và lỗi server giữ nguyên dữ liệu đang hiển thị',async()=>{
  const f=await runtime('SuperAdmin'),{C}=f.admin();C.key='sach';C.actions['book-delete']({dataset:{id:'1'}});assert.match(f.popup,/Ẩn sách đã có giao dịch/);assert.equal(f.requests.filter(r=>r.method==='DELETE').length,0);
  f.mutate(async()=>({ok:false,status:400,json:async()=>({message:'Không thể xóa.'})}));await C.pending();await tick();assert.equal(f.R.D.books.length,6);assert.equal(f.R.D.books[0].visible,true);assert.equal(f.messages.at(-1),'Không thể xóa.');
});
test('lỗi mạng báo cáo hiển thị retry, không xuất số liệu giả',async()=>{
  const f=await runtime('SuperAdmin'),{api}=f.admin();f.fail('offline');api.render('/admin/thong-ke',new URLSearchParams());await tick();api.render('/admin/thong-ke',new URLSearchParams());assert.match(f.nodes['#admin-content'].innerHTML,/Thử lại/);assert.doesNotMatch(f.nodes['#admin-content'].innerHTML,/Giá vốn mẫu/);
});
test('đọc file Excel thật: file thiếu cột bị chặn; file hợp lệ tạo đúng request, không thêm mảng giả',async()=>{
  const fs=require('node:fs'),path=require('node:path'),XLSX=require('../../validation/integration/xlsx.full.min.js');
  const f=await runtime('SuperAdmin'),{C}=f.admin();C.key='danh-muc';f.sandbox.window.XLSX=XLSX;f.sandbox.XLSX=XLSX;
  const preview=f.nodes['#admin-import-preview']={innerHTML:'',textContent:'',isConnected:true},commit=f.nodes['#admin-import-commit']={disabled:true};
  C.actions.import();
  const file=name=>{const b=fs.readFileSync(path.resolve(__dirname,'../../validation/integration/'+name));return{size:b.length,arrayBuffer:async()=>b.buffer.slice(b.byteOffset,b.byteOffset+b.byteLength)};};
  await C.changes['admin-import-file']({files:[file('import-invalid.xlsx')]});assert.equal(commit.disabled,true);assert.match(preview.innerHTML,/Thiếu cột Tên danh mục/);
  await C.changes['admin-import-file']({files:[file('import-valid.xlsx')]});assert.equal(commit.disabled,false);assert.match(preview.innerHTML,/Sẵn sàng nhập/);
  await C.actions['import-commit']();const write=f.requests.find(r=>r.route==='/categories'&&r.method==='POST');assert.deepEqual(JSON.parse(write.options.body),{categoryName:'Danh mục nhập từ giao diện'});assert.equal(f.R.D.categoryRows.length,1);
});
