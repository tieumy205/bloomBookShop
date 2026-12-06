const {test}=require('node:test'),assert=require('node:assert/strict'),fs=require('node:fs'),path=require('node:path');
const {runtime,tick}=require('./remote-fixture.cjs');
test('localStorage cũ không mở phiên hoặc khôi phục giỏ/đơn giả',async()=>{
  const f=await runtime(null,{signed:true,profile:{name:'Tài khoản giả'},cart:[{id:'1',qty:99}],orders:[{id:'FAKE'}]});
  const ui=f.store();ui.render('/tai-khoan',new URLSearchParams('tab=login'));
  assert.match(f.nodes['#main-content'].innerHTML,/Tên đăng nhập/);assert.doesNotMatch(f.nodes['#shop-user-menu'].innerHTML,/Tài khoản giả/);assert.equal(f.nodes['#cart-count'].textContent,0);
});
test('thêm giỏ bị lỗi không đổi badge hoặc ghi localStorage',async()=>{
  const f=await runtime(),ui=f.store();ui.render('/sach');f.fail('offline');ui.onClick({preventDefault(){},target:{closest:s=>s==='[data-shop]'?{dataset:{shop:'add',id:'1'}}:null}});await tick();
  assert.equal(f.nodes['#cart-count'].textContent,0);assert.equal(f.stored.has('bloom-shop-cart'),false);assert.match(f.messages.at(-1),/Không kết nối được server/);
});
test('form lỗi backend không báo lưu thành công hoặc sửa hồ sơ trước khi xác nhận',async()=>{
  const f=await runtime(),ui=f.store();ui.render('/tai-khoan');f.mutate(async()=>({ok:false,status:400,json:async()=>({message:'Số điện thoại không hợp lệ.'})}));
  const form={id:'shop-profile',values:{name:'Tên Không Lưu',phone:'1',email:'x@example.com',gender:'Nam'},reportValidity:()=>true};ui.onSubmit({preventDefault(){},target:form});await tick();
  assert.equal(f.R.state.me.firstName,'Thử');assert.equal(f.messages.at(-1),'Số điện thoại không hợp lệ.');assert.equal(f.stored.has('bloom-shop-profile'),false);
});
test('lọc không có kết quả không sinh sách dự phòng',async()=>{
  const f=await runtime(null),ui=f.store();ui.render('/sach',new URLSearchParams('q=KHONG_TON_TAI'));assert.doesNotMatch(f.nodes['#main-content'].innerHTML,/class="shop-book"/);assert.match(f.nodes['#main-content'].innerHTML,/shop-empty/);
});
test('view chính không nạp hai file dữ liệu mock',()=>{const view=fs.readFileSync(path.join(__dirname,'../Views/Home/Index.cshtml'),'utf8');assert.doesNotMatch(view,/bloom-data\.js|nhanam-catalog\.js/);assert.match(view,/bloom-api\.js/);});
