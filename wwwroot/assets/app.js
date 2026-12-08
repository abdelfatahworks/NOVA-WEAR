const fallbackProducts = [
  { id: 1, name: "Oversized T-Shirt", arabicName: "تيشيرت أوفر سايز", price: 350, category: "men", tag: "الأكثر طلبًا", description: "تيشيرت كاجوال بقصة مريحة وخامة مناسبة للاستخدام اليومي.", imageUrl: "https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?auto=format&fit=crop&w=900&q=85", colors: "أسود,أبيض", sizes: "M,L,XL" },
  { id: 2, name: "Casual Hoodie", arabicName: "هودي كاجوال", price: 750, category: "men", tag: "اختيار مميز", description: "هودي بتصميم بسيط وعملي، مناسب للإطلالات اليومية.", imageUrl: "https://images.unsplash.com/photo-1556821840-3a63f95609a7?auto=format&fit=crop&w=900&q=85", colors: "بيج,أسود", sizes: "M,L,XL" },
  { id: 3, name: "Wide Leg Jeans", arabicName: "بنطلون جينز واسع", price: 650, category: "women", tag: "NEW", description: "جينز بقصة واسعة تضيف لمسة عصرية ومريحة لإطلالتك.", imageUrl: "https://images.unsplash.com/photo-1541099649105-f69ad21f3246?auto=format&fit=crop&w=900&q=85", colors: "أزرق", sizes: "S,M,L" },
  { id: 4, name: "Oversized Sweatshirt", arabicName: "سويت شيرت أوفر سايز", price: 550, category: "women", tag: "قطعة أساسية", description: "سويت شيرت ناعم بتصميم هادي وسهل التنسيق.", imageUrl: "https://images.unsplash.com/photo-1578681994506-b8f463449011?auto=format&fit=crop&w=900&q=85", colors: "أبيض,رمادي", sizes: "S,M,L" }
];

let products = [...fallbackProducts];
let usingFallback = true;
const money = value => `${Number(value || 0).toLocaleString("en-US")} جنيه`;
const field = (item, camel, pascal) => item?.[camel] ?? item?.[pascal];
const productId = p => field(p, "id", "Id");
const getName = p => field(p, "arabicName", "ArabicName") || field(p, "name", "Name") || "منتج NOVA";
const getEnglishName = p => field(p, "name", "Name") || "";
const getImage = p => field(p, "imageUrl", "ImageUrl") || "";
const getPrice = p => field(p, "price", "Price") ?? 0;
const getDesc = p => field(p, "description", "Description") || "";
const getTag = p => field(p, "tag", "Tag") || "NOVA";
const getCategory = p => field(p, "category", "Category") || "";
const escapeHtml = value => String(value ?? "").replace(/[&<>"']/g, char => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" })[char]);

function card(p) {
  const id = encodeURIComponent(productId(p));
  return `<article class="product-card">
    <a class="product-image" href="product.html?id=${id}">
      <img src="${escapeHtml(getImage(p))}" alt="${escapeHtml(getName(p))}" loading="lazy">
      <span class="product-tag">${escapeHtml(getTag(p))}</span>
      <span class="quick-view">عرض التفاصيل ↗</span>
    </a>
    <div class="product-meta"><div><h3>${escapeHtml(getName(p))}</h3><small>${escapeHtml(getEnglishName(p))}</small></div><b>${money(getPrice(p))}</b></div>
  </article>`;
}

async function loadProducts() {
  try {
    const response = await fetch("/api/products", { headers: { Accept: "application/json" } });
    if (!response.ok) throw new Error(`Products API returned ${response.status}`);
    const data = await response.json();
    if (!Array.isArray(data)) throw new Error("Invalid products response");
    products = data;
    usingFallback = false;
  } catch (error) {
    products = [...fallbackProducts];
    usingFallback = true;
    console.info("NOVA WEAR: API unavailable; displaying demo products.", error);
  }
}

function renderProductLists() {
  document.querySelectorAll(".featured-products").forEach(element => {
    element.innerHTML = products.slice(0, 3).map(card).join("");
  });

  document.querySelectorAll(".all-products").forEach(element => {
    const render = category => {
      const filtered = products.filter(p => category === "all" || getCategory(p).toLowerCase() === category);
      element.innerHTML = filtered.length ? filtered.map(card).join("") : '<p class="form-note">لا توجد منتجات في هذا القسم حاليًا.</p>';
      const count = document.querySelector(".results-count");
      if (count) count.textContent = `${filtered.length} منتج`;
    };
    render("all");
    const toolbar = element.parentElement;
    toolbar?.querySelectorAll(".filter").forEach(button => {
      button.addEventListener("click", () => {
        toolbar.querySelectorAll(".filter").forEach(item => item.classList.remove("active"));
        button.classList.add("active");
        render(button.dataset.filter || "all");
      });
    });
  });
}

async function renderProductDetails() {
  const detail = document.getElementById("product-detail");
  if (!detail) return;

  const id = Number(new URLSearchParams(location.search).get("id"));
  let product = products.find(item => Number(productId(item)) === id);
  if (!product && Number.isInteger(id) && id > 0) {
    try {
      const response = await fetch(`/api/products/${id}`, { headers: { Accept: "application/json" } });
      if (response.ok) product = await response.json();
    } catch (error) {
      console.info("Could not load product details from API.", error);
    }
  }
  if (!product) product = products[0];
  if (!product) {
    detail.innerHTML = '<p class="form-note">المنتج غير موجود حاليًا. <a href="shop.html">العودة للمنتجات</a></p>';
    return;
  }

  const colors = String(field(product, "colors", "Colors") || "").split(",").map(x => x.trim()).filter(Boolean);
  const sizes = String(field(product, "sizes", "Sizes") || "").split(",").map(x => x.trim()).filter(Boolean);
  detail.innerHTML = `<div class="detail-image"><img src="${escapeHtml(getImage(product))}" alt="${escapeHtml(getName(product))}"></div>
    <div class="detail-copy"><span class="eyebrow">NOVA COLLECTION</span><h1>${escapeHtml(getName(product))}</h1>
    <p class="english-name">${escapeHtml(getEnglishName(product))}</p><strong class="detail-price">${money(getPrice(product))}</strong>
    <p>${escapeHtml(getDesc(product))}</p>
    <div class="choice"><b>الألوان المتاحة</b><div>${colors.length ? colors.map(color => `<span class="choice-chip">${escapeHtml(color)}</span>`).join("") : "<span>يرجى الاستفسار</span>"}</div></div>
    <div class="choice"><b>المقاسات</b><div>${sizes.length ? sizes.map(size => `<span class="choice-chip">${escapeHtml(size)}</span>`).join("") : "<span>يرجى الاستفسار</span>"}</div></div>
    <a class="btn btn-dark" href="contact.html">استفسر عن المنتج <span>←</span></a><p class="form-note">لإتمام الطلب، تواصل مع فريق NOVA WEAR.</p></div>`;
}

async function initializeStore() {
  await loadProducts();
  renderProductLists();
  await renderProductDetails();
  if (usingFallback) {
    document.documentElement.dataset.productsSource = "demo";
  } else {
    delete document.documentElement.dataset.productsSource;
  }
}

initializeStore();

const menuToggle = document.querySelector(".menu-toggle");
if (menuToggle) menuToggle.addEventListener("click", () => document.querySelector(".nav")?.classList.toggle("open"));

const contactForm = document.getElementById("contact-form");
if (contactForm) contactForm.addEventListener("submit", event => {
  event.preventDefault();
  const note = document.getElementById("form-note");
  if (note) note.textContent = "شكرًا لتواصلك! نموذج التواصل يحتاج ربطًا بخدمة بريد أو Backend لاستقبال الرسائل فعليًا.";
});
