/* Dữ liệu hoàn toàn giả lập. Không kết nối dịch vụ hay cơ sở dữ liệu. */
window.BloomData = (() => {
    const categories = ['Văn học', 'Kinh tế', 'Phát triển bản thân', 'Thiếu nhi', 'Tâm lý – Kỹ năng', 'Khoa học'];
    const seeds = [
        ['Nhà giả kim','Paulo Coelho',79000,99000,0,'#e8cf83','#4a3826','☀',36],
        ['Đắc nhân tâm','Dale Carnegie',86000,108000,2,'#b63e35','#fff4d7','❋',8],
        ['Cây cam ngọt của tôi','José Mauro de Vasconcelos',95000,125000,0,'#a5c9cb','#244c4f','♧',42],
        ['Bước chậm lại giữa thế gian vội vã','Hae Min',108000,135000,4,'#e9dfca','#4d5c51','❧',6],
        ['Tâm lý học về tiền','Morgan Housel',139000,189000,1,'#e5e0d2','#2c4a42','◎',28],
        ['Hoàng tử bé','Antoine de Saint-Exupéry',68000,85000,3,'#acbfd5','#203b64','✧',53],
        ['Một thoáng ta rực rỡ ở nhân gian','Ocean Vương',129000,159000,0,'#bbd1a7','#354a35','❦',18],
        ['Thói quen nguyên tử','James Clear',149000,199000,2,'#ede9dc','#725d3b','⠿',24],
        ['Lược sử thời gian','Stephen Hawking',125000,150000,5,'#24374b','#ece6cf','◉',7],
        ['Dế mèn phiêu lưu ký','Tô Hoài',72000,90000,3,'#bec99d','#38472a','♧',65],
        ['Người giàu có nhất thành Babylon','George S. Clason',89000,110000,1,'#d4b184','#4b382b','◇',21],
        ['Đi tìm lẽ sống','Viktor E. Frankl',88000,110000,4,'#e4d9b8','#615032','✳',33],
        ['Tuổi trẻ đáng giá bao nhiêu?','Rosie Nguyễn',82000,100000,2,'#b1cddd','#244d6d','✦',4],
        ['Cho tôi xin một vé đi tuổi thơ','Nguyễn Nhật Ánh',85000,100000,0,'#e6c98c','#574329','⌂',48],
        ['Vũ trụ trong vỏ hạt dẻ','Stephen Hawking',156000,195000,5,'#37466b','#e7dfc3','✺',14],
        ['Totto-chan bên cửa sổ','Kuroyanagi Tetsuko',99000,120000,3,'#cfb3a1','#473a32','❀',30],
        ['Nghĩ giàu và làm giàu','Napoleon Hill',118000,148000,1,'#354e4a','#f1d7a0','♜',17],
        ['Hiểu về trái tim','Minh Niệm',126000,158000,4,'#c1cdb3','#46543c','♡',40]
    ];
    const books = seeds.map((x,i) => ({id:`S${String(i+1).padStart(3,'0')}`,name:x[0],author:x[1],price:x[2],original:x[3],category:categories[x[4]],color:x[5],ink:x[6],symbol:x[7],stock:x[8],publisher:i%2?'NXB Trẻ':'NXB Hội Nhà Văn',year:2025+i%2,pages:180+i*19,visible:true,isNew:i>=10,best:i<8,description:'Có những cuốn sách đến đúng lúc, để lại trong ta một góc nhìn mới và những suy ngẫm thật lâu. '+x[0]+' là một lời mời dành thời gian cho bản thân, lắng nghe những câu chuyện và khám phá vẻ đẹp của cuộc sống qua từng trang viết. Một lựa chọn để đọc chậm, cảm nhận và chia sẻ cùng người bạn yêu quý.'}));
    const customers = ['Nguyễn Thu Hà','Trần Minh Khang','Lê Hoàng Anh','Phạm Ngọc Linh','Võ Thảo Vy','Đặng Đức Huy','Bùi Mai Phương','Đỗ Gia Bảo'].map((name,i)=>({id:`KH00${i+1}`,name,email:`bandoc${i+1}@example.com`,phone:`09012345${String(i+10)}`,address:`${12+i*7} Nguyễn Văn Cừ, Phường Chợ Quán, TP. Hồ Chí Minh`,status:'Hoạt động'}));
    const staff = [{id:'NV001',name:'Nguyễn Minh Anh',email:'minhanh@example.com',phone:'0901234567',role:'Quản trị viên',status:'Hoạt động'},{id:'NV002',name:'Trần Bảo Ngọc',email:'baongoc@example.com',phone:'0902345678',role:'Nhân viên bán hàng',status:'Hoạt động'},{id:'NV003',name:'Lê Quốc Bảo',email:'quocbao@example.com',phone:'0903456789',role:'Nhân viên kho',status:'Hoạt động'}];
    const suppliers = [{id:'NCC001',name:'Công ty sách Nhã Nam',contact:'Nguyễn Thị Lan',phone:'02435146876',email:'lienhe@example.com',address:'59 Đỗ Quang, Hà Nội',status:'Hoạt động'},{id:'NCC002',name:'Nhà xuất bản Trẻ',contact:'Trần Văn Nam',phone:'02839316289',email:'nxbtre@example.com',address:'161B Lý Chính Thắng, TP. Hồ Chí Minh',status:'Hoạt động'},{id:'NCC003',name:'Công ty sách Alpha Books',contact:'Lê Minh Tú',phone:'02437226235',email:'alpha@example.com',address:'80 Dịch Vọng Hậu, Hà Nội',status:'Hoạt động'}];
    const orders = Array.from({length:72},(_,i)=>{
        const customer=customers[i%customers.length];
        const items=[{bookId:books[i%books.length].id,qty:1+i%3,price:books[i%books.length].price},{bookId:books[(i+3)%books.length].id,qty:1,price:books[(i+3)%books.length].price}];
        const subtotal=items.reduce((s,x)=>s+x.qty*x.price,0), discount=i%4===0?20000:0,shipping=subtotal>=299000?0:25000;
        return {id:`HD${String(1088-i).padStart(5,'0')}`,customerId:customer.id,customer:customer.name,phone:customer.phone,address:customer.address,staff:staff[i%3].name,date:`2026-${String(11-Math.floor(i/7)).padStart(2,'0')}-${String(8-i%7).padStart(2,'0')}`,status:['Chờ xác nhận','Đang xử lý','Đang giao','Hoàn thành','Hoàn thành','Đã hủy'][i%6],payment:i%3?'Thanh toán khi nhận hàng':'Chuyển khoản',paid:i%3?'Chưa thanh toán':'Đã thanh toán',items,subtotal,discount,shipping,total:subtotal-discount+shipping};
    });
    const receipts=Array.from({length:16},(_,i)=>{
        const items=[{bookId:books[i%18].id,qty:20+i*2,price:Math.round(books[i%18].price*.6/1000)*1000},{bookId:books[(i+2)%18].id,qty:15,price:50000}];
        const subtotal=items.reduce((s,x)=>s+x.qty*x.price,0);
        return {id:`PN${String(126-i).padStart(4,'0')}`,supplier:suppliers[i%3].name,staff:staff[i%3].name,date:`2026-11-${String(8-i%7).padStart(2,'0')}`,completed:i%3?'2026-11-08':'',status:i%3?'Hoàn thành':'Bản nháp',items,subtotal,discount:50000,shipping:0,total:subtotal-50000};
    });
    const promotions=[{id:'KM001',name:'Chào bạn đọc mới',type:'Voucher',code:'BLOOM20',value:20000,start:'2026-11-01',end:'2026-12-31',status:'Đang áp dụng'},{id:'KM002',name:'Tháng của những trang sách',type:'Khuyến mãi sản phẩm',code:'THANG11',value:15000,start:'2026-11-01',end:'2026-11-30',status:'Đang áp dụng'},{id:'KM003',name:'Đọc nhiều, nhận nhiều',type:'Khuyến mãi hóa đơn',code:'DOCSACH',value:30000,start:'2026-12-01',end:'2026-12-31',status:'Sắp diễn ra'}];
    return {categories,books,customers,staff,suppliers,orders,receipts,promotions,categoryRows:categories.map((name,i)=>({id:`DM00${i+1}`,name,description:'Những cuốn sách dành cho bạn yêu '+name.toLowerCase(),status:'Hiển thị'}))};
})();
