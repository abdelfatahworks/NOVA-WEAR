# NOVA WEAR – النسخة المدمجة (Frontend + ASP.NET Core API + EF Core)

## ما تم في خطوة الدمج الثالثة
- ربط الصفحة الرئيسية وقائمة المنتجات وتفاصيل المنتج بـ `GET /api/products` و`GET /api/products/{id}`.
- عرض المنتجات القادمة من SQL Server عند توفر الـ API.
- الإبقاء على 4 منتجات تجريبية كخطة بديلة إذا كان الـ API أو قاعدة البيانات غير متاحين.
- دعم أسماء خصائص JSON بصيغتي camelCase وPascalCase.
- فلترة المنتجات حسب القسم من الواجهة.
- إضافة معالجة لأخطاء الاتصال وحالات عدم وجود منتجات.
- تحسين التعامل مع النصوص القادمة من قاعدة البيانات قبل إدراجها في HTML.

## المتطلبات
- .NET 8 SDK
- SQL Server LocalDB (مع Visual Studio) أو SQL Server وتعديل Connection String في `appsettings.json`.
- Visual Studio 2022 أو VS Code.

## تشغيل المشروع لأول مرة
افتح Terminal داخل مجلد المشروع ثم نفّذ الأوامر بالترتيب:

```bash
dotnet restore
dotnet tool install --global dotnet-ef --version 8.0.11
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

إذا كانت أداة `dotnet-ef` مثبتة بالفعل، تجاوز أمر التثبيت. وإذا كان لديك Migration باسم `InitialCreate` بالفعل، لا تنشئها مرة ثانية؛ نفّذ `dotnet ef database update` فقط.

بعد إنشاء قاعدة البيانات، يضيف التطبيق 4 منتجات تجريبية تلقائيًا إذا كان جدول المنتجات فارغًا.

## فتح الموقع والـ API
- افتح عنوان التشغيل الذي يظهر في Terminal لمشاهدة الموقع.
- Swagger متاح في وضع Development على `/swagger`.
- قائمة المنتجات: `GET /api/products`
- فلترة حسب القسم: `GET /api/products?category=men`
- منتج محدد: `GET /api/products/1`
- إضافة منتج: `POST /api/products`
- تعديل منتج: `PUT /api/products/1`
- حذف منتج: `DELETE /api/products/1`

## اختبار الربط يدويًا
1. شغّل التطبيق بعد تنفيذ أوامر قاعدة البيانات أعلاه.
2. افتح `/api/products` وتأكد أن الاستجابة تحتوي على المنتجات.
3. افتح الصفحة الرئيسية وصفحة المنتجات وتأكد أن المنتجات تظهر.
4. غيّر قيمة منتج من قاعدة البيانات ثم حدّث الصفحة للتأكد من ظهور القيمة الجديدة.
5. افتح صفحة التفاصيل من زر «عرض التفاصيل» وتأكد من ظهور بيانات المنتج الصحيح.

## مثال JSON لإضافة منتج
```json
{
  "name": "Classic T-Shirt",
  "arabicName": "تيشيرت كلاسيك",
  "category": "men",
  "description": "تيشيرت يومي بتصميم بسيط.",
  "price": 400,
  "imageUrl": "https://example.com/product.jpg",
  "tag": "NEW",
  "sizes": "M,L,XL",
  "colors": "أسود,أبيض",
  "isActive": true
}
```

## حدود النسخة الحالية قبل التسليم النهائي
- بيانات المنتجات والصور الحالية تجريبية ويجب استبدالها ببيانات وصور العميل.
- نموذج التواصل يعرض رسالة توضيحية فقط؛ لم يتم ربطه بإرسال بريد أو تخزين الرسائل.
- نقاط `POST/PUT/DELETE` غير محمية بتسجيل دخول أو صلاحيات لوحة تحكم؛ لا تنشرها على الإنترنت قبل إضافة المصادقة والتفويض.
- حذف المنتج حاليًا حذف نهائي من قاعدة البيانات.
- يجب تنفيذ أوامر Migration وقاعدة البيانات على جهاز يحتوي على .NET 8 وSQL Server.
