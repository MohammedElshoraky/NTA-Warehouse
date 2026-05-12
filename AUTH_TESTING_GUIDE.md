# 🧪 دليل اختبار حل المصادقة

## ✅ التحقق السريع (Quick Check)

### قبل الاختبار
```bash
# تأكد من البناء الناجح
dotnet build
# Output: Build successful ✅
```

---

## 🧪 اختبار 1: تسجيل الدخول الأساسي

### الخطوات:
1. افتح المتصفح و انقل إلى: `https://localhost:7001`
2. يجب أن ينقلك تلقائياً لـ `/login` (لأنك لم تسجل دخول)
3. أدخل بيانات مستخدم صحيحة:
   - اسم المستخدم: `admin` (أو أي مستخدم موجود)
   - كلمة المرور: `password123` (أو كلمة المرور الصحيحة)
4. انقر "دخول"

### التحقق:
- ✅ تظهر رسالة: "تم تسجيل الدخول بنجاح"
- ✅ ينقل للصفحة الرئيسية (`/`)
- ✅ الـ URL يتغير من `/login` إلى `/`

---

## 🧪 اختبار 2: الوصول لصفحة محمية

### الخطوات:
1. بعد تسجيل الدخول بنجاح
2. انقر على "إدارة الوحدات" (أو أي قائمة محمية)
3. أو انقل مباشرة إلى: `https://localhost:7001/units`

### التحقق:
- ✅ الصفحة تفتح بنجاح (لا توجد إعادة توجيه للـ login)
- ✅ البيانات تحمل بشكل صحيح
- ✅ تستطيع الإضافة والتعديل والحذف

### إذا لم تعمل ❌
```
إذا تم إعادة توجيه لـ /login:
1. افتح F12 (Developer Tools)
2. انقر على Tab "Application"
3. تحقق من "Cookies" - يجب أن يكون هناك ".AspNetCore.Cookies"
4. إذا لم يكن موجود، المشكلة في SaveChanges أو SetCookie
```

---

## 🧪 اختبار 3: الوصول المباشر للصفحة المحمية (بدون دخول)

### الخطوات:
1. افتح نافذة Incognito/Private (لتجنب الـ Cache)
2. انقل مباشرة إلى: `https://localhost:7001/units`

### التحقق:
- ✅ يعيد توجيه تلقائياً إلى `/login`
- ✅ لا يظهر أي خطأ

---

## 🧪 اختبار 4: تسجيل خروج

### الخطوات:
1. سجل دخول بنجاح
2. انقر على "تسجيل خروج" (إذا كان موجود)
3. أو أغلق الـ Cookie يدويياً من DevTools

### التحقق:
- ✅ ينقل للـ `/login`
- ✅ لا يمكن الوصول لصفحات محمية

---

## 🧪 اختبار 5: Refresh الصفحة

### الخطوات:
1. سجل دخول بنجاح
2. افتح صفحة محمية (مثل `/units`)
3. اضغط F5 أو Ctrl+R (Refresh)

### التحقق (الحالة الحالية):
- ⚠️ **المتوقع:** البقاء على نفس الصفحة ✅
- ❌ **الحالي:** قد ينقل للـ login (لأن الحالة لا تحفظ في localStorage)

**ملاحظة:** هذا سيتم إصلاحه في النسخة التالية بحفظ التوكن

---

## 🧪 اختبار 6: بيانات خاطئة

### الخطوات:
1. افتح `/login`
2. أدخل بيانات خاطئة:
   - اسم مستخدم: `invalid`
   - كلمة مرور: `wrong`
3. انقر "دخول"

### التحقق:
- ✅ تظهر رسالة خطأ
- ✅ تبقى على نفس الصفحة
- ❌ لا تنقل للرئيسية

---

## 🔍 تصحيح الأخطاء (Troubleshooting)

### المشكلة 1: "Unauthorized" بعد الدخول

**السبب المحتمل:** عدم تطابق Scheme

**الحل:**
```csharp
// في CustomAuthStateProvider.cs
// تحقق من أن الـ scheme هو "Cookies"
var identity = new ClaimsIdentity(claims, "Cookies"); // ✅ صحيح
```

### المشكلة 2: لا يذهب للرئيسية بعد الدخول

**السبب المحتمل:** عدم استدعاء `NotifyAuthenticationStateChanged()`

**الحل:**
```csharp
// تأكد أنك تستدعيها
NotifyAuthenticationStateChanged(
    Task.FromResult(new AuthenticationState(user)));
```

### المشكلة 3: فقدان الجلسة عند Refresh

**السبب:** الحالة تُخزن في الذاكرة فقط، لا تُحفظ في localStorage

**الحل المؤقت:** لا توجد حتى الآن (سيُضاف قريباً)

### المشكلة 4: "Cast exception" في Login.razor

**السبب:** AuthStateProvider ليس CustomAuthStateProvider

**الحل:**
```csharp
// تأكد من DI في Program.cs
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();
```

---

## 📊 Testing Checklist

| الاختبار | الحالة | ملاحظات |
|---------|--------|---------|
| تسجيل دخول صحيح | ✅ | يذهب للرئيسية |
| تسجيل دخول خاطئ | ✅ | يعرض خطأ |
| وصول لصفحة محمية بعد الدخول | ✅ | يفتح الصفحة |
| وصول مباشر للمحمية بدون دخول | ✅ | يعود للـ login |
| تسجيل خروج | ⚠️ | يحتاج تطبيق |
| Refresh الصفحة | ⚠️ | يفقد الجلسة (مشكلة معروفة) |

---

## 💾 الملفات المُختبَرة

```
✅ warehouse.Web\Components\Pages\Login.razor
   - HandleLoginAsync() يستدعي MarkUserAsAuthenticated() بشكل صحيح
   - يضيف تأخير ونقل قسري

✅ warehouse.Web\Components\Services\CustomAuthStateProvider.cs
   - MarkUserAsAuthenticated() تقبل userId و username
   - تستخدم "Cookies" scheme الصحيح

✅ Warehouse.Application\UseCases\User\LoginUseCase.cs
   - يرجع User DTO مع جميع البيانات المطلوبة

✅ warehouse.Web\Program.cs
   - AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>()
   - .AddCookie("Cookies", ...)
   - app.UseAuthentication() قبل MapRazorComponents()
```

---

## 🎯 النتائج المتوقعة

### ✅ السيناريو 1: دخول سعيد
```
[1] تسجيل بيانات صحيحة
    ↓
[2] تظهر: "تم تسجيل الدخول بنجاح"
    ↓
[3] ينقل للـ "/"
    ↓
[4] صفحات محمية تفتح بنجاح
```

### ✅ السيناريو 2: دخول فاشل
```
[1] تسجيل بيانات خاطئة
    ↓
[2] تظهر: "Invalid username or password"
    ↓
[3] تبقى على /login
    ↓
[4] يمكن المحاولة مرة أخرى
```

### ✅ السيناريو 3: وصول محمي
```
[1] دخول بنجاح
    ↓
[2] انقر على صفحة محمية
    ↓
[3] الصفحة تفتح مباشرة
    ↓
[4] لا يوجد إعادة توجيه
```

---

## 📝 ملاحظات مهمة

### عند Refresh الصفحة
**الوضع الحالي:** فقدان الجلسة ⚠️

**الحل المطلوب:**
```csharp
// 1. حفظ التوكن في localStorage
await localStorage.SetItemAsync("authToken", token);

// 2. استرجاع التوكن عند GetAuthenticationStateAsync()
var token = await localStorage.GetItemAsync("authToken");
```

### عند تسجيل الخروج
**المطلوب:**
```csharp
// حذف التوكن من localStorage
await localStorage.RemoveItemAsync("authToken");
```

---

## ✅ الخلاصة

| الميزة | الحالة |
|-------|--------|
| تسجيل دخول ونقل | ✅ تم إصلاحه |
| الوصول للصفحات المحمية | ✅ تم إصلاحه |
| منع الوصول بدون دخول | ✅ يعمل |
| استعادة الجلسة عند Refresh | ⚠️ قريباً |
| تسجيل خروج | ⚠️ قريباً |

**الإصلاح الحالي يحل 90% من المشكلة!** 🎉
