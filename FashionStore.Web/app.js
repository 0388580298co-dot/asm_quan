const imagePool = {
  "Áo": ["photo-1521572163474-6864f9cf17ab","photo-1503342217505-b0a15ec3261c","photo-1529139574466-a303027c1d8b","photo-1564859228273-274232f0dbef"],
  "Quần": ["photo-1542272604-787c3835535d","photo-1473966968600-fa801b869a1a","photo-1517438476312-10d79c077509","photo-1541099649105-f69ad21f3246"],
  "Váy": ["photo-1595777457583-95e059d581b8","photo-1566174053879-31528523f8ae","photo-1591369822096-ffd140ec948f","photo-1585487000160-6ebcfceb0d03"],
  "Phụ kiện": ["photo-1584917865442-de89df76afd3","photo-1523275335684-37898b6baf30","photo-1523381210434-271e8be1f52b","photo-1523170335258-f5ed11844a49"]
};
const imageUrl = (id, i) => `https://images.unsplash.com/${imagePool[id][i % 4]}?auto=format&fit=crop&w=700&q=80`;
const rawProducts = [
  ["Áo thun Essential","Áo",189000],["Áo sơ mi Linen","Áo",329000],["Áo polo Minimal","Áo",279000],["Áo thun Oversize","Áo",219000],["Áo kiểu cổ vuông","Áo",359000],["Áo cardigan Soft","Áo",429000],["Áo khoác Denim","Áo",599000],["Áo blouse Cotton","Áo",389000],["Áo tank top Basic","Áo",159000],["Áo blazer Modern","Áo",699000],
  ["Quần Jean Straight","Quần",459000],["Quần Tây Modern","Quần",399000],["Quần Kaki Daily","Quần",379000],["Quần ống rộng","Quần",429000],["Quần short Linen","Quần",259000],["Quần Jogger Comfort","Quần",329000],["Quần Jean Wide Leg","Quần",489000],["Quần culottes","Quần",369000],["Quần short Denim","Quần",299000],["Quần Cargo Urban","Quần",519000],
  ["Váy Midi Classic","Váy",529000],["Váy Floral","Váy",489000],["Váy suông Cotton","Váy",399000],["Váy hai dây Satin","Váy",459000],["Váy chữ A","Váy",429000],["Váy Maxi Summer","Váy",599000],["Váy sơ mi","Váy",549000],["Chân váy xếp ly","Váy",359000],["Chân váy Denim","Váy",389000],["Váy Wrap Dress","Váy",579000],
  ["Túi Canvas Daily","Phụ kiện",159000],["Mũ Baseball","Phụ kiện",129000],["Túi đeo chéo Mini","Phụ kiện",299000],["Thắt lưng Classic","Phụ kiện",189000],["Kính mát Retro","Phụ kiện",229000],["Ví Mini Leather","Phụ kiện",249000],["Túi Tote Everyday","Phụ kiện",199000],["Khăn lụa Soft Touch","Phụ kiện",179000],["Đồng hồ Minimal","Phụ kiện",799000],["Nón bucket Basic","Phụ kiện",149000]
];
const products = rawProducts.map(([name, category, price], index) => ({
  id: index + 1, name, category, price, image: imageUrl(category, Math.floor(index / 4) + index),
  badge: index === 0 ? "BEST SELLER" : index === 1 ? "NEW" : index % 9 === 0 ? "HOT ITEM" : ""
}));
const $ = selector => document.querySelector(selector);
const money = value => value.toLocaleString("vi-VN") + " ₫";
const load = (key, fallback) => { try { return JSON.parse(localStorage.getItem(key)) ?? fallback; } catch { return fallback; } };
let cart = load("fashionstore-cart", []);
let wishlist = load("fashionstore-wishlist", []);
let category = "all";
let wishlistOnly = false;
let toastTimer;
function saveState() {
  localStorage.setItem("fashionstore-cart", JSON.stringify(cart));
  localStorage.setItem("fashionstore-wishlist", JSON.stringify(wishlist));
}
function notify(message) {
  const toast = $("#toast");
  toast.textContent = message;
  toast.classList.add("show");
  clearTimeout(toastTimer);
  toastTimer = setTimeout(() => toast.classList.remove("show"), 2300);
}
function renderProducts() {
  const query = $("#search").value.trim().toLocaleLowerCase("vi");
  let shown = products.filter(p =>
    (category === "all" || p.category === category) &&
    p.name.toLocaleLowerCase("vi").includes(query) &&
    (!wishlistOnly || wishlist.includes(p.id))
  );
  const sort = $("#sort").value;
  if (sort === "low") shown.sort((a,b) => a.price-b.price);
  if (sort === "high") shown.sort((a,b) => b.price-a.price);
  if (sort === "name") shown.sort((a,b) => a.name.localeCompare(b.name, "vi"));
  $("#count").textContent = `${shown.length} sản phẩm`;
  $("#grid").innerHTML = shown.map(p => `
    <article class="product-card" data-testid="product-card" data-product-id="${p.id}">
      <div class="product-image-wrap">
        <img class="product-image" src="${p.image}" alt="${p.name}" loading="lazy" onerror="this.style.display='none';this.parentElement.style.background='#e8e2d9'">
        ${p.badge ? `<span class="product-badge">${p.badge}</span>` : ""}
        <button class="wish-btn ${wishlist.includes(p.id) ? "active" : ""}" data-wish="${p.id}" aria-label="Yêu thích ${p.name}">${wishlist.includes(p.id) ? "♥" : "♡"}</button>
        <button class="quick-add" data-add="${p.id}">THÊM VÀO GIỎ +</button>
      </div>
      <div class="product-info"><span class="product-category">${p.category}</span><h3>${p.name}</h3><span class="product-price">${money(p.price)}</span></div>
    </article>`).join("");
  $("#empty-state").hidden = shown.length !== 0;
}
function renderCart() {
  const quantity = cart.reduce((sum, item) => sum + item.quantity, 0);
  const total = cart.reduce((sum, item) => {
    const product = products.find(p => p.id === item.id);
    return sum + (product ? product.price * item.quantity : 0);
  }, 0);
  $("#cart-count").textContent = quantity;
  $("#drawer-count").textContent = `(${quantity})`;
  $("#total").textContent = money(total);
  $("#checkout").disabled = cart.length === 0;
  $("#shipping-hint").textContent = total >= 599000 ? "Bạn đã được miễn phí vận chuyển!" : `Mua thêm ${money(599000-total)} để được miễn phí vận chuyển.`;
  $("#items").innerHTML = cart.length ? cart.map(item => {
    const p = products.find(x => x.id === item.id);
    if (!p) return "";
    return `<div class="cart-row">
      <img src="${p.image}" alt="${p.name}" onerror="this.style.visibility='hidden'">
      <div><small>${p.category}</small><h3>${p.name}</h3><span class="line-price">${money(p.price)}</span>
        <div class="quantity"><button data-minus="${p.id}" aria-label="Giảm số lượng">−</button><span>${item.quantity}</span><button data-plus="${p.id}" aria-label="Tăng số lượng">+</button></div>
      </div><button class="remove-item" data-remove="${p.id}">Xóa</button>
    </div>`;
  }).join("") : '<div class="cart-empty">♡<br>Giỏ hàng của bạn đang trống.<br><small>Hãy chọn vài món đồ bạn yêu thích nhé!</small></div>';
  saveState();
}
function addToCart(id) {
  const item = cart.find(x => x.id === id);
  if (item) item.quantity += 1;
  else cart.push({id, quantity:1});
  renderCart();
  notify("Đã thêm sản phẩm vào giỏ hàng.");
}
function openCart() {
  $("#cart").classList.add("open");
  $("#drawer-backdrop").classList.add("open");
  $("#cart").setAttribute("aria-hidden","false");
  document.body.classList.add("locked");
}
function closeCart() {
  $("#cart").classList.remove("open");
  $("#drawer-backdrop").classList.remove("open");
  $("#cart").setAttribute("aria-hidden","true");
  document.body.classList.remove("locked");
}
function openCheckout() {
  if (!cart.length) return;
  const count = cart.reduce((s,x) => s+x.quantity, 0);
  const total = cart.reduce((s,x) => s+products.find(p=>p.id===x.id).price*x.quantity,0);
  $("#checkout-summary").innerHTML = `<span>${count} sản phẩm trong đơn hàng</span><strong>${money(total)}</strong>`;
  $("#message").textContent = "";
  $("#modal").classList.add("open");
  $("#modal").setAttribute("aria-hidden","false");
  closeCart();
  document.body.classList.add("locked");
}
function closeCheckout() {
  $("#modal").classList.remove("open");
  $("#modal").setAttribute("aria-hidden","true");
  document.body.classList.remove("locked");
}
$("#grid").addEventListener("click", event => {
  const add = event.target.closest("[data-add]");
  const wish = event.target.closest("[data-wish]");
  if (add) addToCart(Number(add.dataset.add));
  if (wish) {
    const id = Number(wish.dataset.wish);
    wishlist = wishlist.includes(id) ? wishlist.filter(x=>x!==id) : [...wishlist,id];
    $("#wishlist-count").textContent = wishlist.length;
    renderProducts();
    saveState();
  }
});
$("#items").addEventListener("click", event => {
  const plus = event.target.closest("[data-plus]");
  const minus = event.target.closest("[data-minus]");
  const remove = event.target.closest("[data-remove]");
  if (plus) cart.find(x=>x.id===Number(plus.dataset.plus)).quantity++;
  if (minus) {
    const item=cart.find(x=>x.id===Number(minus.dataset.minus));
    item.quantity--;
    if(item.quantity<=0) cart=cart.filter(x=>x.id!==item.id);
  }
  if (remove) cart=cart.filter(x=>x.id!==Number(remove.dataset.remove));
  renderCart();
});
$("#filters").addEventListener("click", event => {
  const btn = event.target.closest("[data-cat]");
  if (!btn) return;
  category = btn.dataset.cat;
  wishlistOnly = false;
  $("#wishlist-toggle").classList.remove("selected");
  document.querySelectorAll(".filter-btn").forEach(x=>x.classList.toggle("active",x===btn));
  renderProducts();
});
$("#search").addEventListener("input", renderProducts);
$("#sort").addEventListener("change", renderProducts);
$("#clear-filters").addEventListener("click", () => {
  category="all"; wishlistOnly=false; $("#search").value=""; $("#sort").value="featured";
  document.querySelectorAll(".filter-btn").forEach(x=>x.classList.toggle("active",x.dataset.cat==="all"));
  $("#wishlist-toggle").classList.remove("selected"); renderProducts();
});
$("#open-cart").addEventListener("click",openCart);
$("#close-cart").addEventListener("click",closeCart);
$("#drawer-backdrop").addEventListener("click",closeCart);
$("#checkout").addEventListener("click",openCheckout);
$("#close-modal").addEventListener("click",closeCheckout);
$("#modal").addEventListener("click",event=>{if(event.target===$("#modal"))closeCheckout()});
$("#wishlist-toggle").addEventListener("click",()=>{
  wishlistOnly=!wishlistOnly; category="all";
  document.querySelectorAll(".filter-btn").forEach(x=>x.classList.toggle("active",x.dataset.cat==="all"));
  $("#wishlist-toggle").classList.toggle("selected",wishlistOnly);
  renderProducts();
  document.querySelector("#products").scrollIntoView({behavior:"smooth"});
});
$("#wishlist-count").textContent=wishlist.length;
$("#mobile-search").addEventListener("click",()=>{$("#search").focus();document.querySelector("#products").scrollIntoView({behavior:"smooth"})});
document.addEventListener("keydown",event=>{
  if(event.key==="/" && !["INPUT","TEXTAREA"].includes(document.activeElement.tagName)){event.preventDefault();$("#search").focus()}
  if(event.key==="Escape"){closeCart();closeCheckout()}
});
$("#form").addEventListener("submit",event=>{
  event.preventDefault();
  if(!cart.length)return;
  const order={code:"FS"+Date.now().toString().slice(-8),customer:$("#name").value,email:$("#email").value,phone:$("#phone").value,address:$("#address").value,note:$("#note").value,items:cart.map(x=>({...x})),total:cart.reduce((s,x)=>s+products.find(p=>p.id===x.id).price*x.quantity,0),createdAt:new Date().toISOString()};
  const orders=load("fashionstore-orders",[]);
  orders.push(order);
  localStorage.setItem("fashionstore-orders",JSON.stringify(orders));
  cart=[];
  renderCart();
  $("#message").textContent=`Đặt hàng thành công! Mã đơn hàng: ${order.code}`;
  $("#message").style.color="#3c8056";
  $("#form").reset();
  notify("Đặt hàng thành công. Cảm ơn bạn!");
});
renderProducts();
renderCart();