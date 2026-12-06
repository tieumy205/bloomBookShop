/* Bloom Book Shop — giao diện dùng dữ liệu và phiên xác thực từ /backend/*. */
(() => {
'use strict';
const D=window.BloomData, $=(s,r=document)=>r.querySelector(s), $$=(s,r=document)=>[...r.querySelectorAll(s)];
const esc=v=>String(v??'').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
const money=n=>new Intl.NumberFormat('vi-VN').format(Number(n)||0)+'đ';
const date=v=>v?new Date(String(v).includes('T')?v:v+'T12:00:00').toLocaleDateString('vi-VN'):'—';
const paths={search:'<circle cx="10.5" cy="10.5" r="6.5"/><path d="m16 16 4.5 4.5"/>',bag:'<path d="M5 7h14l1 14H4L5 7Z"/><path d="M9 8V6a3 3 0 0 1 6 0v2"/>',user:'<circle cx="12" cy="7" r="4"/><path d="M4 21v-2a8 8 0 0 1 16 0v2"/>',book:'<path d="M3 4h6l3 2 3-2h6v16h-6l-3 2-3-2H3V4Z"/><path d="M12 6v16"/>',arrow:'<path d="M4 12h16m-6-6 6 6-6 6"/>','arrow-up-right':'<path d="M6 18 18 6M6 6h12v12"/>',truck:'<path d="M2 5h12v12H2V5Zm12 5h4l4 5v2h-8"/><circle cx="6" cy="18" r="2"/><circle cx="18" cy="18" r="2"/>',shield:'<path d="m12 2 8 3v6c0 5-8 11-8 11S4 16 4 11V5l8-3Z"/><path d="m8 11 3 3 5-5"/>',return:'<path d="M3 10a9 9 0 1 1 2 9M3 4v6h6"/>',heart:'<path d="M20 4a5 5 0 0 0-8 2 5 5 0 0 0-8-2c-5 5 2 11 8 16 6-5 13-11 8-16Z"/>',chart:'<path d="M4 3v18h17M8 16v-5m5 5V6m5 10v-8"/>',grid:'<rect x="3" y="3" width="7" height="7" rx="1"/><rect x="14" y="3" width="7" height="7" rx="1"/><rect x="3" y="14" width="7" height="7" rx="1"/><rect x="14" y="14" width="7" height="7" rx="1"/>',tag:'<path d="M3 3h9l10 10-9 9L3 12V3Z"/><circle cx="7.5" cy="7.5" r="1"/>',receipt:'<path d="M5 2v20l3-2 4 2 4-2 3 2V2l-3 2-4-2-4 2-3-2Z"/><path d="M8 8h8M8 12h8M8 16h5"/>',box:'<path d="m12 2 10 5v10l-10 5-10-5V7l10-5Zm0 10L2 7m10 5 10-5M12 12v10M7 4.5l10 5"/>',users:'<circle cx="9" cy="7" r="3"/><path d="M2 21v-3a7 7 0 0 1 14 0v3m0-17a3 3 0 0 1 0 6m3 4a7 7 0 0 1 3 6"/>',store:'<path d="M3 10v11h18V10M2 10l3-7h14l3 7H2Zm7 11v-7h6v7"/>',menu:'<path d="M3 6h18M3 12h18M3 18h18"/>',logout:'<path d="M9 3H3v18h6m7-15 6 6-6 6M8 12h14"/>',plus:'<path d="M12 4v16M4 12h16"/>',close:'<path d="m6 6 12 12M6 18 18 6"/>',check:'<path d="m5 12 4 4L20 5"/>',download:'<path d="M12 3v12m-5-5 5 5 5-5M4 16v5h16v-5"/>',upload:'<path d="M12 16V3m-5 5 5-5 5 5M4 16v5h16v-5"/>',filter:'<path d="M3 4h18l-7 8v7l-4 2v-9L3 4Z"/>',edit:'<path d="m16 3 5 5L8 21H3v-5L16 3ZM13 6l5 5"/>',trash:'<path d="M3 6h18M8 6V3h8v3M5 6l1 15h12l1-15M9 10v7m6-7v7"/>',wallet:'<rect x="3" y="5" width="19" height="16" rx="2"/><path d="M3 7V3h15v2m4 7h-6v5h6"/>',spark:'<path d="m12 2 3 7 7 3-7 3-3 7-3-7-7-3 7-3 3-7Z"/>',leaf:'<path d="M20 3C5 1 0 12 7 18S23 14 20 3ZM4 21 17 8"/>'};
const icon=name=>`<svg class="icon" viewBox="0 0 24 24" aria-hidden="true">${paths[name]||paths.book}</svg>`;
function hydrate(){ $$('[data-icon]').forEach(el=>{el.innerHTML=icon(el.dataset.icon)}); }
let route='',params=new URLSearchParams();
const fold=v=>String(v??'').normalize('NFD').replace(/[\u0300-\u036f]/g,'').replace(/đ/g,'d').toLowerCase();
const cover=b=>`<div role="img" aria-label="Bìa minh họa: ${esc(b.name)}" class="book-cover cover-${D.books.indexOf(b)%5}" style="--cover:${b.color};--cover-ink:${b.ink}"><span class="cover-author">${esc(b.author)}</span><span class="cover-title">${esc(b.name)}</span><span class="cover-symbol">${b.symbol}</span><span class="cover-publisher">TỦ SÁCH BLOOM</span></div>`;
const empty=(title,sub)=>`<div class="empty">${icon('book')}<h3>${title}</h3><p>${sub}</p></div>`;
const button=(action,label,ic='',cls='',extra='')=>`<button type="button" data-action="${action}" class="${cls}" ${extra}>${ic?icon(ic)+' ':''}${label}</button>`;
function toast(message){const el=document.createElement('div');el.className='toast';el.innerHTML=icon('check')+`<span>${esc(message)}</span>`;$('#toast-root').append(el);setTimeout(()=>el.remove(),4500);}
function table(headers,rows,footer=''){return `<div class="table-scroll"><table><thead><tr>${headers.map(h=>`<th scope="col">${h}</th>`).join('')}</tr></thead><tbody>${rows.length?rows.join(''):`<tr><td colspan="${headers.length}">${empty('Chưa có kết quả','Hãy thử thay đổi điều kiện tìm kiếm.')}</td></tr>`}</tbody>${footer?`<tfoot>${footer}</tfoot>`:''}</table></div>`;}
function modal(title,content,wide=false){const previous=document.activeElement;$('#modal-root').innerHTML=`<div class="modal-overlay"><section class="modal ${wide?'wide':''}" role="dialog" aria-modal="true" aria-labelledby="modal-heading"><div class="modal-title"><h2 id="modal-heading">${title}</h2>${button('close-modal','', 'close','icon-button','aria-label="Đóng hộp thoại"')}</div>${content}</section></div>`;document.body.style.overflow='hidden';$('#modal-root')._returnFocus=previous;setTimeout(()=>$('.modal input:not([type=hidden]),.modal button')?.focus(),0);}
function closeModal(){const previous=$('#modal-root')._returnFocus;$('#modal-root').innerHTML='';document.body.style.overflow='';previous?.focus();}
function excelDownload(rows,title){if(!window.XLSX){toast('Thư viện Excel chưa tải được. Hãy kiểm tra kết nối và thử lại.');return;}const sheet=XLSX.utils.json_to_sheet(rows.length?rows:[{'Thông báo':'Không có dữ liệu phù hợp'}]);sheet['!cols']=Object.keys(rows[0]||{}).map(k=>({wch:Math.min(55,Math.max(k.length+3,...rows.map(x=>String(x[k]??'').length+2)))}));const wb=XLSX.utils.book_new();XLSX.utils.book_append_sheet(wb,sheet,'Du lieu');XLSX.writeFile(wb,'Bloom-'+title.replace(/[^\p{L}\p{N} -]/gu,'')+'.xlsx');toast('Đã xuất file Excel từ dữ liệu đang hiển thị.');}
function printDocument(title,html,total){const frame=document.createElement('iframe');frame.title='Bản in '+title;frame.style.cssText='position:fixed;width:1px;height:1px;right:0;bottom:0;border:0';document.body.append(frame);const doc=frame.contentDocument;doc.open();doc.write(`<!doctype html><html lang="vi"><head><meta charset="utf-8"><title>${esc(title)}</title><style>body{font:12px/1.6 Arial,sans-serif;color:#111827;margin:35px}h1{font-size:23px;color:#2563eb}h2{font-size:18px}h3{font-size:14px}header{border-bottom:1px solid #ddd;padding-bottom:15px;margin-bottom:20px}header p{color:#6b7280}table{border-collapse:collapse;width:100%;font-size:10px}th,td{border-bottom:1px solid #ddd;padding:9px;text-align:left;white-space:normal}th{background:#f8fafc}.detail-facts{display:grid;grid-template-columns:1fr 1fr;gap:12px}.detail-facts dt{color:#6b7280}.detail-facts dd{margin:0}.full{grid-column:1/-1}.summary-line{display:flex;justify-content:space-between;padding:7px}.total{font-weight:bold;border-top:1px solid #ddd}.detail-actions,button,.notice{display:none}.badge{font-size:10px}.print-total{text-align:right;font-weight:bold;margin-top:20px}tr{break-inside:avoid}@page{size:A4;margin:15mm}</style></head><body><header><h1>Bloom Book Shop</h1><h2>${esc(title)}</h2><p>Ngày xuất: ${new Date().toLocaleString('vi-VN')}</p></header>${html}${total!==undefined?`<p class="print-total">Tổng tiền: ${money(total)}</p>`:''}<p style="font-size:10px;color:#6b7280;margin-top:30px">Bản xuất từ hệ thống Bloom Book Shop.</p></body></html>`);doc.close();frame.onload=()=>{frame.contentWindow.focus();frame.contentWindow.print();setTimeout(()=>frame.remove(),60000);};toast('Trong hộp thoại in, chọn “Lưu dưới dạng PDF” để tải báo cáo.');}

const adminUI = window.BloomAdmin.create({D, esc, icon, money, date, table, modal, closeModal, toast, cover, fold, emptyState:empty, excelDownload, printDocument, renderRoot:()=>render(), removeCartBook:()=>{}});
const storeUI=window.BloomStore.create({esc,icon,money,modal,closeModal,toast});
const adminLoginUI=window.BloomAdminLogin.create({icon,toast});
const isAdminLogin=()=>['/admin','/admin/dang-nhap','/admin/login'].includes(route);
function showShell(){const login=isAdminLogin(),admin=route.startsWith('/admin/')&&!login;$('#customer-shell').hidden=admin||login;$('#admin-shell').hidden=!admin;$('#admin-login-shell').hidden=!login;return {login,admin};}
function render(){
 const {login,admin}=showShell();
 if(login){storeUI.leave();adminUI.leave();adminLoginUI.render(params);}
 else if(admin) {storeUI.leave();adminUI.render(route,params);}
 else {
 adminUI.leave();
 storeUI.render(route,params);
 }
 hydrate();
}
let navigation=0;
async function navigate(){
 const current=++navigation,parts=(location.hash.slice(1)||'/').split('?');route=parts[0].replace(/\/$/,'')||'/';if(route==='/admin/tai-khoan')route='/admin/tong-quan';params=new URLSearchParams(parts[1]||'');closeModal();
 if(route==='/tai-khoan'&&params.get('staff')==='1'){location.hash='/admin';return;}
 const {login,admin}=showShell();
 if(login){render();window.scrollTo(0,0);return;}
 const target=$(admin?'#admin-content':'#main-content');target.innerHTML='<div class="skeleton" role="status" aria-live="polite">Đang tải dữ liệu…</div>';target.setAttribute('aria-busy','true');
 try {
   if(!await window.BloomRemote.prepare(route)||current!==navigation)return;
   const role=window.BloomRemote.state.role;
   if(admin&&!['Admin','SuperAdmin'].includes(role)){location.hash='/admin?next='+encodeURIComponent(route+(params.toString()?'?'+params:''));return;}
   const protectedPage=['/gio-hang','/thanh-toan','/xac-nhan-don-hang'].includes(route)||route.startsWith('/don-hang/')||(route==='/tai-khoan'&&!['login','register'].includes(params.get('tab')));
   if(!admin&&protectedPage&&role!=='Customer') {location.hash=['Admin','SuperAdmin'].includes(role)?'/admin/tong-quan':'/tai-khoan?tab=login&next='+encodeURIComponent(route+(params.toString()?'?'+params:''));return;}
   storeUI.sync();render();window.scrollTo(0,0);
 } catch(error){if(current===navigation)target.innerHTML=`<div class="empty" role="alert"><h2>Chưa tải được dữ liệu</h2><p>${esc(error.message)}</p><button type="button" data-action="retry">Thử lại</button></div>`;}
 finally{if(current===navigation)target.removeAttribute('aria-busy');}
}
function action(a){if(a==='close-modal')closeModal();if(a==='retry')navigate();}
document.addEventListener('click',e=>{if(adminUI.onClick(e)||storeUI.onClick(e))return;if(e.target.closest('.skip-link')){e.preventDefault();const target=$(isAdminLogin()?'#admin-login-shell':route.startsWith('/admin/')?'#admin-content':'#main-content');target.focus();target.scrollIntoView();return;}const el=e.target.closest('[data-action]');if(el){e.preventDefault();action(el.dataset.action,el);}if(e.target.classList.contains('modal-overlay'))closeModal();});
document.addEventListener('keydown',e=>{if(adminUI.onKeydown(e))return;if(e.key==='Escape'){if($('.modal'))closeModal();else {$('#master-detail-panel')?.classList.remove('drawer-open');$$('.shop-user,.shop-categories').forEach(el=>el.removeAttribute('open'));}}if(e.key==='Tab'&&$('.modal')){const focusable=$$('a[href],button:not(:disabled),input:not(:disabled),select,textarea', $('.modal')),first=focusable[0],last=focusable.at(-1);if(e.shiftKey&&document.activeElement===first){last.focus();e.preventDefault();}else if(!e.shiftKey&&document.activeElement===last){first.focus();e.preventDefault();}}});
document.addEventListener('input',e=>{if(!adminUI.onInput(e))storeUI.onInput(e);});
document.addEventListener('change',e=>{if(!adminUI.onChange(e))storeUI.onChange(e);});
document.addEventListener('submit',e=>{if(!adminLoginUI.onSubmit(e)&&!adminUI.onSubmit(e))storeUI.onSubmit(e);});
$('#toggle-sidebar').addEventListener('click',()=>{document.body.classList.toggle('collapsed');$('#toggle-sidebar').setAttribute('aria-expanded',document.body.classList.contains('collapsed'));});
window.addEventListener('hashchange',navigate);
hydrate();navigate();
})();
