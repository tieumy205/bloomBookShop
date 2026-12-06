const {test}=require('node:test'),assert=require('node:assert/strict');
const {runtime,tick}=require('./remote-fixture.cjs');

test('đăng nhập mua sách luôn về trang chủ và gửi employee=false',async()=>{
  for(const next of ['', '/tai-khoan', '/admin/sach', '/thanh-toan?bookId=3&quantity=2']){
  const f=await runtime(null),ui=f.store();ui.render('/tai-khoan',new URLSearchParams({tab:'login',next}));
  assert.doesNotMatch(f.nodes['#main-content'].innerHTML,/Loại tài khoản|name="employee"/);
  f.mutate(async()=>({ok:true,status:200,json:async()=>({role:'Customer'})}));
  ui.onSubmit({preventDefault(){},target:{id:'shop-auth',dataset:{register:'false'},values:{userName:'reader',password:'fixture-password',employee:'true'},reportValidity:()=>true,reset(){}}});
  await tick();
  assert.equal(JSON.parse(f.requests.find(r=>r.route==='/account/login').options.body).employee,false);
  assert.equal(f.sandbox.location.hash,'/');
  }
});

async function adminLogin(next='',response={role:'Admin'}){
  const f=await runtime(null);f.nodes['#admin-login-shell']={innerHTML:''};f.load('admin/bloom-admin-login.js');
  const ui=f.sandbox.window.BloomAdminLogin.create(f.u);ui.render(new URLSearchParams({next}));
  const button={},errorBox={},form={id:'admin-login-form',isConnected:true,values:{userName:'staff',password:'fixture-password',employee:'false'},reportValidity:()=>true,reset(){},setAttribute(){},removeAttribute(){},querySelector:s=>s.startsWith('button')?button:errorBox};
  f.mutate(async()=>({ok:true,status:200,json:async()=>response}));
  return {f,ui,form,button,errorBox};
}

test('đăng nhập quản trị luôn gửi employee=true và quay về đúng hóa đơn',async()=>{
  const {f,ui,form}=await adminLogin('/admin/hoa-don?id=12');
  assert.match(f.nodes['#admin-login-shell'].innerHTML,/Đăng nhập quản trị/);
  assert.doesNotMatch(f.nodes['#admin-login-shell'].innerHTML,/Loại tài khoản|<select|Đăng ký/);
  ui.onSubmit({preventDefault(){},target:form});await tick();
  assert.equal(JSON.parse(f.requests.find(r=>r.route==='/account/login').options.body).employee,true);
  assert.equal(f.sandbox.location.hash,'/admin/hoa-don?id=12');
});

test('admin login chặn redirect ngoài quản trị và chặn submit lặp',async()=>{
  const {f,ui,form}=await adminLogin('//example.com');
  ui.onSubmit({preventDefault(){},target:form});ui.onSubmit({preventDefault(){},target:form});await tick();
  assert.equal(f.sandbox.location.hash,'/admin/tong-quan');
  assert.equal(f.requests.filter(r=>r.route==='/account/login').length,1);
});

test('lỗi đăng nhập hiển thị tại form, không điều hướng và cho phép thử lại',async()=>{
  const {f,ui,form,button,errorBox}=await adminLogin();
  f.mutate(async()=>({ok:false,status:401,json:async()=>({message:'Sai tên đăng nhập hoặc mật khẩu.'})}));
  ui.onSubmit({preventDefault(){},target:form});await tick();
  assert.match(errorBox.textContent,/Sai tên đăng nhập/);assert.equal(errorBox.hidden,false);assert.equal(button.disabled,false);assert.equal(f.sandbox.location.hash,'');
});

async function router(role,hash){
  const f=await runtime(role),listeners={};
  for(const id of ['customer-shell','admin-shell','admin-login-shell','modal-root','toggle-sidebar'])f.nodes['#'+id]={innerHTML:'',style:{},setAttribute(){},removeAttribute(){},addEventListener(){}};
  f.sandbox.document.body.style={};f.sandbox.document.addEventListener=()=>{};
  f.sandbox.window.scrollTo=()=>{};f.sandbox.window.addEventListener=(name,fn)=>listeners[name]=fn;
  const api={render(){},leave(){},sync(){},onClick(){},onSubmit(){},onKeydown(){},onInput(){},onChange(){}};
  f.sandbox.window.BloomAdmin={create:()=>api};f.sandbox.window.BloomStore={create:()=>api};
  f.load('admin/bloom-admin-login.js');f.sandbox.location.hash=hash;
  const before=f.requests.length;f.load('bloom.js');await tick();return {f,before,listeners};
}

test('/admin mở login riêng ngay cả khi đã đăng nhập, không cần tải catalog',async()=>{
  for(const role of [null,'Customer','Admin','SuperAdmin']){
    const {f,before}=await router(role,'#/admin');
    assert.equal(f.nodes['#admin-login-shell'].hidden,false);
    assert.equal(f.nodes['#customer-shell'].hidden,true);assert.equal(f.nodes['#admin-shell'].hidden,true);
    assert.match(f.nodes['#admin-login-shell'].innerHTML,/admin-login-form/);assert.equal(f.requests.length,before);
  }
});

test('truy cập quản trị chưa đăng nhập chuyển đến login riêng và giữ id',async()=>{
  const {f}=await router(null,'#/admin/hoa-don?id=12');
  assert.equal(f.sandbox.location.hash,'/admin?next='+encodeURIComponent('/admin/hoa-don?id=12'));
});
