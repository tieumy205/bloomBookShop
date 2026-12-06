const {test}=require('node:test'),assert=require('node:assert/strict');
const {runtime,tick}=require('./remote-fixture.cjs');
const click=(ui,action,id)=>ui.onClick({preventDefault(){},target:{closest:s=>s==='[data-shop]'?{dataset:{shop:action,id}}:null}});

test('Mua ngay chuyển đúng sách/số lượng, không gọi API giỏ và giữ lựa chọn qua đăng nhập',async()=>{
  for(const role of [null,'Customer']){
    const f=await runtime(role),ui=f.store();ui.render('/sach/3');
    ui.onChange({target:{dataset:{qty:'product'},value:'2',max:'3',closest:s=>s==='.shop-quantity'?{outerHTML:''}:null}});
    click(ui,'buy-product','3');await tick();
    assert.equal(f.requests.filter(r=>r.route==='/cart'&&r.method==='POST').length,0);
    const target='/thanh-toan?bookId=3&quantity=2';
    assert.equal(f.sandbox.location.hash,role?target:'/tai-khoan?tab=login&next='+encodeURIComponent(target));
  }
});

test('thanh toán mua ngay chỉ báo giá/đặt sách trong URL, không lấy sản phẩm có sẵn trong giỏ',async()=>{
  const f=await runtime();f.R.state.member.cart=[{bookID:1,cartDetailID:10,quantity:1}];
  const address={addressID:1,receiverName:'Nguyễn Thử',receiverPhone:'0901234567',detailAddress:'47 Bà Triệu',province:'Hà Nội',district:'',isDefault:true};
  f.R.state.member.addresses=[address];
  f.mutate(async(route)=>({ok:true,status:200,json:async()=>route.endsWith('/quote')?{subtotal:200000,discount:0,shipping:25000,total:225000,items:[{bookId:3,quantity:2,unitPrice:100000}]}:{id:99}}));
  const ui=f.store();ui.render('/thanh-toan',new URLSearchParams('bookId=3&quantity=2'));await tick();
  const html=f.nodes['#main-content'].innerHTML;assert.match(html,/Sách 3/);assert.doesNotMatch(html,/Sách 1/);
  const quote=JSON.parse(f.requests.find(r=>r.route==='/orders/direct/quote').options.body);assert.equal(quote.bookId,3);assert.equal(quote.quantity,2);assert.equal(quote.cartDetailIds,undefined);
  ui.onSubmit({preventDefault(){},target:{id:'shop-checkout',reportValidity:()=>true,values:{name:address.receiverName,phone:address.receiverPhone,address:address.detailAddress,city:address.province,district:'',payment:'1',delivery:'1'}}});await tick();
  const payload=JSON.parse(f.requests.find(r=>r.route==='/orders/direct/checkout').options.body);assert.equal(payload.bookId,3);assert.equal(payload.quantity,2);assert.equal(payload.cartDetailIds,undefined);
  assert.equal(f.R.state.member.cart[0].cartDetailID,10);assert.equal(f.sandbox.location.hash,'/xac-nhan-don-hang?id=99');
  assert.equal(f.requests.filter(r=>r.route.startsWith('/cart')&&r.method!=='GET').length,0);
});

test('mua ngay sách không hợp lệ không đưa giỏ hàng sang checkout',async()=>{
  const f=await runtime();f.R.state.member.cart=[{bookID:1,cartDetailID:10,quantity:1}];const ui=f.store();
  ui.render('/thanh-toan',new URLSearchParams('bookId=999&quantity=1'));await tick();
  assert.match(f.nodes['#main-content'].innerHTML,/Sách chưa sẵn sàng/);assert.doesNotMatch(f.nodes['#main-content'].innerHTML,/shop-mini-items/);
  assert.equal(f.requests.filter(r=>r.route.includes('/quote')).length,0);
});

test('đơn chờ xác nhận có nút hủy trong chi tiết, cần xác nhận; đơn đã xác nhận không có quyền hủy',async()=>{
  const f=await runtime(),ui=f.store();ui.render('/don-hang/1');assert.match(f.nodes['#main-content'].innerHTML,/data-shop="cancel-order"/);
  click(ui,'cancel-order','1');assert.match(f.popup,/Hủy đơn hàng/);assert.equal(f.requests.filter(r=>r.route.endsWith('/cancel')).length,0);
  f.mutate(async()=>({ok:true,status:204,json:async()=>null}));click(ui,'confirm');await tick();assert.equal(f.requests.filter(r=>r.route==='/orders/1/cancel').length,1);
  f.R.state.member.orders[0].status='Confirmed';ui.sync();ui.render('/don-hang/1');assert.doesNotMatch(f.nodes['#main-content'].innerHTML,/data-shop="cancel-order"/);
  click(ui,'cancel-order','1');await tick();assert.equal(f.requests.filter(r=>r.route==='/orders/1/cancel').length,1);
});

test('voucher dùng radio một lựa chọn; chuyển mã gửi lại đúng promotionId',async()=>{
  const f=await runtime();f.R.state.public.offers=[1,2].map(id=>({promotion:{promotionID:id,promotionName:'Ưu đãi '+id,promotionType:'voucher',startDate:'2024-01-01',finishDate:'2099-12-31'},voucher:{voucherName:'Mã '+id,voucherCode:'BLOOM'+id,discountPercent:10},products:[]}));
  f.mutate(async()=>({ok:true,status:200,json:async()=>({subtotal:100000,discount:10000,shipping:25000,total:115000,items:[]})}));
  const ui=f.store();ui.render('/thanh-toan',new URLSearchParams('bookId=2'));await tick();ui.render();
  const html=f.nodes['#main-content'].innerHTML;assert.equal((html.match(/type="radio" name="shopVoucher"/g)||[]).length,2);assert.doesNotMatch(html,/Đã chọn<\/button>/);
  for(const code of ['BLOOM1','BLOOM2']){ui.onChange({target:{dataset:{shopChange:'voucher'},value:code,closest:()=>null}});await tick();}
  const quotes=f.requests.filter(r=>r.route==='/orders/direct/quote');assert.equal(JSON.parse(quotes.at(-1).options.body).promotionId,2);
  ui.render();assert.equal((f.nodes['#main-content'].innerHTML.match(/name="shopVoucher"[^>]*checked/g)||[]).length,1);
});

test('báo cáo sách có top 10 theo từng chỉ số; bảng/xuất chỉ lấy 10 dòng doanh thu',async()=>{
  const f=await runtime('SuperAdmin');const rows=Array.from({length:12},(_,i)=>({code:String(i+1),name:'Tên sách '+(i+1),orderCount:1,quantity:i+1,revenue:1200-i*10,profit:100}));
  f.report({rows,revenue:rows.reduce((s,r)=>s+r.revenue,0),profit:1200,orderCount:12});
  const {api,C}=f.admin();C.key='thong-ke';C.state().reportGroup=3;api.render('/admin/thong-ke',new URLSearchParams());await tick();api.render('/admin/thong-ke',new URLSearchParams());
  assert.equal(C.exportData.rows.length,10);assert.equal(C.exportData.total,rows.slice(0,10).reduce((s,r)=>s+r.revenue,0));
  C.pages['thong-ke']();
  assert.equal(C.chartSpecs.find(x=>x.id==='report-sales').labels.length,10);assert.equal(C.chartSpecs.find(x=>x.id==='report-top').labels[0],'Tên sách 12');
});

test('Tổng chi/Thu–Chi truyền group và kỳ ngày/tháng/quý/năm đúng, giữ cột xuất',async()=>{
  const f=await runtime('SuperAdmin');f.report({rows:[{code:'2026',name:'2026',receiptCount:2,orderCount:1,income:150000,expense:200000,balance:-50000}],income:150000,expense:200000,balance:-50000,receiptCount:2,orderCount:1});
  const {api,C}=f.admin();C.key='thong-ke';
  for(const group of [4,5])for(const period of ['day','month','quarter','year']){
    C.state().reportGroup=group;C.state().filters={time:'Ngày',from:'2024-01-01',to:'2026-12-31',period};
    api.render('/admin/thong-ke',new URLSearchParams());await tick();api.render('/admin/thong-ke',new URLSearchParams());
    const query=new URLSearchParams(f.requests.filter(r=>r.route.startsWith('/reports?')).at(-1).route.split('?')[1]);
    assert.equal(query.get('group'),group===4?'expense':'cashflow');assert.equal(query.get('period'),period);
    assert.equal(C.exportData.rows[0]['Tổng chi'],200000);
    if(group===5){assert.equal(C.exportData.rows[0]['Chênh lệch'],-50000);assert.match(f.nodes['#admin-content'].innerHTML,/không phản ánh ngày thực nhận/);}
  }
});
