// Chỉ dùng trong test: transport fixture cho lỗi mạng, quyền và render.
const fs=require('node:fs'),path=require('node:path'),vm=require('node:vm');
const root=path.resolve(__dirname,'../wwwroot/js');
const tick=()=>new Promise(resolve=>setImmediate(resolve));
const escape=v=>String(v??'').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
function database(role){
  const books=[1,2,3,4,5,6].map(id=>({bookID:id,bookName:'Sách '+id,authorName:'Tác giả',publicationYear:2026,publisherName:'NXB',quotedPrice:125000,salePrice:100000,stockQuantity:id,averageCost:50000,minStock:10,status:'show',coverType:'PaperBack',isbn:null,imageURL:'/images/book-placeholder.svg',pageCount:100}));
  const actor={employeeID:1,firstName:'My',lastName:'Diệp',role:role||'SuperAdmin',email:'my@example.com',numberPhone:'0900000001',status:'Active',password:''};
  const customer={userID:1,userName:'reader',firstName:'Thử',lastName:'Nguyễn',email:'reader@example.com',numberPhone:'0901234567',gender:'Nam',status:'Active',password:''};
  const orders=[{orderID:1,userID:1,receiverName:'Nguyễn Thử',receiverPhone:'0901234567',shippingAddress:'Hà Nội',employeeID:1,paymentID:1,shippingMethodID:1,createAt:'2026-01-01T12:00:00',status:'Processing',paymentStatus:'Unpaid',subTotal:100000,discountAmount:0,shippingFee:25000,finalAmount:125000}];
  return{actor,books,categories:[{categoryID:1,categoryName:'Văn học'}],categoryLinks:books.map(b=>({bookID:b.bookID,categoryID:1})),suppliers:[],customers:[customer],staff:[actor],orders,orderItems:[{orderID:1,orderDetailID:1,bookID:1,quantity:1,unitPrice:100000,costPrice:50000}],receipts:[],receiptItems:[],offers:[],ledger:[{bookID:1,inventoryTransactionID:1,transactionType:'sale',quantity:1,oldValue:2,newValue:1,orderID:1,createAt:'2026-01-01T12:00:00'}],addresses:[],sales:{1:1},payments:[{paymentID:1,paymentName:'COD'}],shipping:[{shippingMethodID:1,methodName:'Tiêu chuẩn',fee:25000,freeShipThreshold:299000,isActive:true}]};
}
async function runtime(role='Customer',storedSeed={}){
  const db=database(role),requests=[],messages=[],nodes={},stored=new Map(Object.entries(storedSeed).map(([k,v])=>['bloom-shop-'+k,JSON.stringify(v)]));
  let popup='',failure=null,mutation=null,reportData=null;
  const node=()=>({innerHTML:'',outerHTML:'',textContent:'',isConnected:true,classList:{add(){},remove(){},toggle(){},contains(){return false;}},focus(){},setAttribute(){},removeAttribute(){}});
  ['main-content','cart-count','shop-user-menu','shop-category-menu','admin-nav','admin-breadcrumb','staff-role','staff-name','staff-avatar','admin-content','admin-detail'].forEach(k=>nodes['#'+k]=node());
  const sandbox={window:{},document:{body:{classList:{add(){},remove(){},contains(){return true;}}},querySelector:s=>nodes[s]||null,querySelectorAll:()=>[]},localStorage:{getItem:k=>stored.get(k)||null,setItem:(k,v)=>stored.set(k,v)},location:{hash:''},URLSearchParams,Intl,Date,console,setTimeout,clearTimeout,setInterval(){},FormData:class{constructor(form){this.values=form?.values||{};}[Symbol.iterator](){return Object.entries(this.values)[Symbol.iterator]();}}};
  sandbox.fetch=async(url,options={})=>{
    const method=options.method||'GET',route=url.replace('/backend','');requests.push({route,method,options});
    if(failure)throw new Error(failure);
    let status=200,data;
    if(route==='/account/token')data={token:'csrf-fixture'};
    else if(route==='/account/me'&&method==='GET'){if(role===null){status=401;data={};}else data=role==='Customer'?db.customers[0]:db.actor;}
    else if(route==='/presentation/catalog'||route==='/presentation/admin')data=db;
    else if(route==='/presentation/customer')data={profile:db.customers[0],addresses:[],cart:[],orders:db.orders,orderItems:db.orderItems,books:[]};
    else if(method!=='GET'&&mutation)return mutation(route,options);
    else if(route.startsWith('/reports'))data=reportData?(typeof reportData==='function'?reportData(route):reportData):{rows:[{code:'1',name:'Diệp My',orderCount:1,quantity:1,revenue:100000,profit:50000}],revenue:100000,profit:50000,orderCount:1};
    else data={};
    return{status,ok:status<400,json:async()=>data};
  };
  const context=vm.createContext(sandbox),load=file=>vm.runInContext(fs.readFileSync(path.join(root,file),'utf8'),context,{filename:file});
  load('bloom-api.js');const R=sandbox.window.BloomRemote;await R.prepare(role==='Customer'||role===null?'/':'/admin/sach');
  const u={D:R.D,esc:escape,icon:()=>'<svg></svg>',money:v=>String(v)+'đ',date:v=>v||'—',table:(h,rows,f='')=>'<table>'+h.join('|')+rows.join('')+f+'</table>',modal:(t,c)=>popup=t+c,closeModal:()=>popup='',toast:t=>messages.push(t),cover:()=>'',fold:v=>String(v??'').toLowerCase(),emptyState:()=>'<p>Không có dữ liệu</p>',excelDownload(){},printDocument(){},removeCartBook(){},renderRoot(){}};
  return{db,R,context,sandbox,nodes,requests,messages,stored,u,load,get popup(){return popup;},fail(message){failure=message;},mutate(fn){mutation=fn;},report(data){reportData=data;},store(){load('store/bloom-store.js');const api=sandbox.window.BloomStore.create(u);api.sync();return api;},admin(){['admin/bloom-admin.js','admin/bloom-admin-catalog.js','admin/bloom-admin-transactions.js','admin/bloom-admin-audience.js','admin/bloom-admin-reports.js','admin/bloom-admin-directory.js','admin/bloom-admin-remote.js'].forEach(load);let C;sandbox.window.BloomAdminModules.push(c=>C=c);const api=sandbox.window.BloomAdmin.create(u);return{api,C};}};
}
module.exports={runtime,tick,root};
