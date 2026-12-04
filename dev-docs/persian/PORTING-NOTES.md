# ممیزی نسخه فارسی ۶.۲.۰ و نقشه راه پورت به ۷.۰.۰.x

این سند کارهایی را که در شاخه `6.2.0.x` برای فارسی‌سازی انجام شده مستند می‌کند و
نقشه راه انتقال آن‌ها به شاخه `7.0.0.x` را با کامیت‌های مرحله‌ای مشخص می‌کند.

---

## ۱. ممیزی شاخه `6.2.0.x`

مبنا: `upstream/6.2.0.x` (کامیت `a4b7903c8`). اختلاف: ۲۷ کامیت، ۹۰ فایل، ~۳۴ هزار خط.

### ۱.۱ نصاب و زبان

| فایل | تغییر |
|---|---|
| `src/Smartstore.Core/Platform/Installation/FaIRSeedData.cs` (جدید) | ۳۳۱۸ خط seed کامل فارسی: ارز، نقش‌ها، روش ارسال، واحدها، کشور/استان، تاکسونومی، محصولات نمونه، تخفیف‌ها، نظرات و… |
| `InstallationStarter.cs` | ثبت `FaIRSeedData` با متادیتا: `fa-IR` / `Persian` / `fa` / `ir.png` / `Rtl = true`؛ افزودن `Rtl = false` به en-US و de-DE |
| `InstallationAppLanguageMetadata.cs` | افزودن پراپرتی `bool Rtl` |
| `InstallationService.cs` | انتقال `Rtl` از متادیتا به موجودیت `Language` |

### ۱.۲ بومی‌سازی

| مورد | جزئیات |
|---|---|
| `LocaleResourcesBuilder.cs` | پارامتر اختیاری چهارم `faValue` در `AddOrUpdate` + overload سه‌زبانه برای Hint |
| همه migrationهای `src/Smartstore.Core/Migrations/*.cs` | ترجمه فارسی هر منبع به‌صورت آرگومان چهارم |
| `SmartDbContextDataSeeder.cs` | ترجمه‌های تکمیلی (Performance/Resiliency/Tax/LegalInfo/Shipping) |
| `App_Data/Localization/App/fa/all.smres.xml` (جدید) | ۲۰۶۳۳ خط / ~۱MB — بسته کامل منابع رابط کاربری |
| `App_Data/Localization/App/fa/head.txt` (جدید) | `638817840000000000` (نسخه migration مبنا) |
| `App_Data/Localization/Installation/installation.fa.xml` (جدید) | ۲۱۲ خط — متن‌های ویزارد نصب |
| `src/Smartstore.Modules/*/Localization/resources.fa-ir.xml` (۱۶ فایل جدید) | AmazonPay, Clickatell, DevTools, Facebook.Auth, Google.Analytics, Google.Auth, Google.MerchantCenter, Microsoft.Auth, OfflinePayment, PayPal, Shipping, ShippingByWeight, Stripe, Tax, Twitter.Auth, WebApi |
| `App_Data/EmailTemplates/fa/*.xml` (۲۷ فایل جدید) | همه قالب‌های ایمیل |

### ۱.۳ تقویم شمسی

| فایل | نقش |
|---|---|
| `src/Smartstore.Web.Common/Persian/PersianCulture.cs` | `CultureInfo` سفارشی با `PersianCalendar` (تزریق تقویم با reflection روی فیلدهای خصوصی)، نام ماه/روز فارسی، الگوی `yyyy/MM/dd` |
| `PersianDateExtensionMethods.cs` | `GetPersianCulture()`، `ToPeString()`، `ConvertDateTime()` (تبدیل ارقام فارسی و پارس `yyyy/MM/dd[ HH:mm[:ss]]`) |
| `DateTimeBinder.cs` | `PersianDateTimeModelBinderProvider` + `DateTimeBinder` برای `DateTime`/`DateTime?` |
| `DateTimeActionFilter.cs` | تنظیم `CurrentCulture`/`CurrentUICulture` روی fa-IR در هر اکشن |
| `src/Smartstore.Web/Program.cs` | ثبت binder و filter فقط وقتی `appContext.IsInstalled` |
| `Views/Shared/EditorTemplates/DateTime.cshtml` | شاخه فارسی با `MdPersianDateTimePicker` و فرمت `YYYY/MM/DD` |
| `Views/Shared/EditorTemplates/Range.cshtml` | تبدیل `/` به `.` در input مخفی |
| `Views/Customer/Info.cshtml` | تاریخ تولد با editor فارسی + بارگذاری CSS تقویم |
| `wwwroot/lib/datetimepicker-persian/` | کتابخانه JS/CSS تقویم شمسی |

### ۱.۴ راست‌به‌چپ (RTL)

| فایل | تغییر |
|---|---|
| `Views/Shared/Layouts/_Document.cshtml` | بارگذاری اسکریپت تقویم فارسی وقتی `UniqueSeoCode == "fa"` |
| `Areas/Admin/Views/Shared/Layouts/_AdminRoot.cshtml` | همان، برای پنل مدیریت |
| `Views/Install/Index.cshtml` | `dir=rtl` بر اساس `IsRightToLeft` + بارگذاری `admin-theme-rtl.css` + اصلاح checkbox |
| `wwwroot/admin/_rtl.scss` | اصلاح `btn-toggle-pwd`، `select.form-control`، آیکون alertها |
| `wwwroot/shared/_rtl-bootstrap.scss` | `form-check-input` راست‌چین |
| `Infrastructure/AdminBundles.cs` | افزودن CSS تقویم فارسی به bundle `admin-theme-rtl.css` |
| `Infrastructure/PublicBundles.cs` | جایگزینی `tempusdominus-bootstrap-4.js` با نسخه فارسی |

### ۱.۵ ارز

در `FaIRSeedData.Alter(IList<Currency>)`:

- **ریال** (`IRR`) — `Rate = 1`، `DisplayLocale = fa-IR`، ارز پیش‌فرض؛ سایر ارزها حذف می‌شوند.
- **تومان** (`IRT`) — `Rate = 0.1` (یک صفر کمتر از ریال)، `DisplayOrder = 1`.

---

## ۲. تفاوت‌های معماری در `7.0.0.x`

1. **seed داده‌ها از C# به JSON منتقل شده است**
   - `InvariantSeedData` / `EnUSSeedData` / `DeDESeedData` و `FaIRSeedData` حذف شده‌اند.
   - داده‌ها: `App_Data/Seed/base/{core,samples}` + overlay هر زبان در `App_Data/Seed/cultures/{culture}/…`
   - مستند کامل: `App_Data/Seed/README.md`؛ کاتالوگ نمونه: `App_Data/Seed/CATALOG.md`
   - منطق بارگذاری: `src/Smartstore.Core/Platform/Installation/Seeding/*`

2. **زبان نصب از پوشه کشف می‌شود** — `InstallationStarter` دیگر زبان‌ها را ثبت نمی‌کند؛
   وجود `cultures/{culture}/culture.json` کافی است (بدون فیلد `Rtl` در آن فایل).

3. **منابع زبان** — از `App_Data/Localization/App/{lang}` به
   `App_Data/Seed/cultures/{culture}/resources/*.smres.xml` + `head.txt` منتقل شده‌اند.

4. **متن ویزارد نصب** — از `App_Data/Localization/Installation/installation.{code}.xml` به
   `App_Data/Seed/cultures/{culture}/installation.xml`.

5. **`Language.Rtl` از قبل وجود دارد** (`ILanguage.Rtl`, `Language.Rtl`) و
   `_Document.cshtml` از `sm-language-attributes-for` استفاده می‌کند (باید بررسی شود که `dir` را ست می‌کند).

6. **کتابخانه datetimepicker حذف شده است** — `wwwroot/lib/datetimepicker*` در ۷.۰ وجود ندارد؛
   باید از ۶.۲ کپی شود. `EditorTemplates/DateTime.cshtml` در ۷.۰ بازنویسی شده (icon tag helper).

7. **`LocaleResourcesBuilder`** باید دوباره پارامتر `faValue` بگیرد (در ۷.۰ حذف شده است).

---

## ۳. نقشه راه پورت (هر مرحله یک کامیت)

| # | کامیت | محتوا |
|---|---|---|
| 1 | `docs: Persian porting notes` | همین سند |
| 2 | `feat(fa): add fa-IR culture and core seed overlays` | `cultures/fa-IR/culture.json`، `installation.xml`، `resources/head.txt`، overlayهای `core/` (ارز ریال/تومان، نقش‌ها، ارسال، واحدها، تاکسونومی، موضوعات، منوها، تنظیمات، آدرس ادمین، مشتریان سیستمی، فروشگاه) |
| 3 | `feat(fa): add Persian locale resources` | `cultures/fa-IR/resources/all.smres.xml` (پورت از ۶.۲ و هم‌تراز با کلیدهای ۷.۰) |
| 4 | `feat(fa): add Persian sample data overlays` | `cultures/fa-IR/samples/**` (دسته‌ها، برندها، محصولات، ویژگی‌ها، تگ‌ها، کمپین‌ها، تخفیف‌ها، rule setها، نام مقادیر variant، HTML توضیحات) |
| 5 | `feat(fa): add Persian email templates` | `App_Data/EmailTemplates/fa/*.xml` |
| 6 | `feat(fa): Persian (Jalali) calendar support` | `Web.Common/Persian/*`، `Program.cs`، `EditorTemplates/DateTime.cshtml`، `Range.cshtml`، `Customer/Info.cshtml`، `wwwroot/lib/datetimepicker-persian/**` |
| 7 | `feat(fa): RTL support` | `_Document.cshtml`، `_AdminRoot.cshtml`، `Install/Index.cshtml`، `_rtl.scss`، `_rtl-bootstrap.scss`، `AdminBundles`، `PublicBundles` |
| 8 | `feat(fa): module resources` | `src/Smartstore.Modules/*/Localization/resources.fa-ir.xml` (اگر ۷.۰ هنوز از این مسیر استفاده کند) |
| 9 | `chore(fa): build and seed tests` | `dotnet build` + `dotnet test --filter Installation` |

### قواعد پورت

- کلیدهای seed هرگز ترجمه یا تغییر نام داده نمی‌شوند؛ ترجمه فقط در `cultures/fa-IR/**`.
- overlay فقط فیلدهای متفاوت را می‌آورد و باید با فایل base هم‌شکل باشد.
- متن‌های HTML بلند در فایل جدا با پسوند `.html` و ارجاع `"@file"`.
- بعد از هر مرحله: `dotnet test test/Smartstore.Core.Tests --filter "FullyQualifiedName~Installation"`.

---

## ۴. وضعیت اجرا (7.0.0.x)

همه مراحل اعمال شد. کامیت‌ها به ترتیب:

| # | کامیت |
|---|---|
| 1 | `19959a276` docs: Persian porting notes |
| 2 | `d4e0109e2` feat(fa): add fa-IR culture and core seed overlays |
| 3 | `eb76efde6` feat(fa): add Persian locale resources (7314 keys) |
| 4 | `d4e0f5f6a` feat(fa): add Persian sample data overlays and unicode slugs |
| 5 | `f16c51001` feat(fa): add Persian email templates |
| 6 | `c226805c7` feat(fa): Persian (Jalali) calendar support |
| 7 | `481675993` feat(fa): RTL support |
| 8 | `9d0f74468` feat(fa): add Persian module resources |
| 9 | `c18ff9cd1` chore(fa): fix sample link and installation language test |

### انحراف‌های آگاهانه از نقشه راه

- **`Rtl` بدون متادیتا**: در ۷.۰ زبان نصب از `culture.json` کشف می‌شود و فیلد `Rtl` ندارد.
  به‌جای افزودن فیلد جدید، `InstallationService` مقدار `Rtl` را از
  `CultureInfo.GetCultureInfo(culture).TextInfo.IsRightToLeft` می‌گیرد (برای `fa-IR` برابر `true`).
- **`en-US` دیگر پیش‌فرض نیست**: `installation.xml` انگلیسی به `IsDefault="false"` تغییر کرد تا
  فارسی پیش‌فرض نصاب باشد؛ هر سه زبان (fa/en/de) هنوز قابل انتخاب‌اند.
- **`Range.cshtml` نیاز به وصله ندارد**: در ۷.۰ مقدارهای slider با `ToStringInvariant` رندر می‌شوند و
  `smartstore.rangeslider.js` جداکننده اعشاری فرهنگ (`/` در fa-IR) را به‌درستی تبدیل می‌کند.
- **SCSSهای RTL از قبل در ۷.۰ هستند**: `_rtl.scss`، `_rtl-bootstrap.scss`، `theme-rtl.scss` و
  `admin`/`skinning` در upstream موجودند و بازنویسی شده‌اند (آیکون‌ها با IconKit و `mirrorInRtl`).
  فقط ست‌کردن `Language.Rtl` و RTL کردن صفحه نصب لازم بود.
- **ماژول‌ها ۱۷ عدد**: علاوه بر ۱۶ ماژول ۶.۲، ماژول جدید `Smartstore.Apple.Auth` هم ترجمه شد.
- **`GetPersianCulture` بدون reflection**: با `Clone()` و ست‌کردن `DateTimeFormat.Calendar = PersianCalendar`
  پیاده شد (سازگار با net11.0).

### نتیجه تست

`dotnet test test/Smartstore.Core.Tests --filter "FullyQualifiedName~Installation"` → **۷۷/۷۷ موفق**.

### فونت فارسی

- فونت متغیر **Vazirmatn** در `src/Smartstore.Web/wwwroot/font/Vazirmatn.woff2` قرار گرفت (سرو از `/font/Vazirmatn.woff2`).
- `wwwroot/shared/_fonts-persian.scss` شامل `@font-face` و قاعده `html[lang="fa"]` است.
- در `Themes/Flex/wwwroot/_fonts.scss` و `wwwroot/admin/theme.scss` ایمپورت شد؛ بنابراین در فروشگاه و پنل مدیریت،
  وقتی زبان صفحه فارسی باشد، همه بخش‌ها (متن، سرتیترها، فرم‌ها و دکمه‌ها) با Vazirmatn نمایش داده می‌شوند.
