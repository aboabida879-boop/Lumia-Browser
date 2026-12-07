# Lumia Lite Browser

تطبيق متصفح خفيف مبني بـ **UWP (.NET / XAML)** ومخصص لتشغيل **فيسبوك الخفيف** (`mbasic.facebook.com`) على هاتف **Nokia Lumia 640 LTE** بنظام **Windows 10 Mobile** (معمارية **ARM** وذاكرة **1GB RAM**)، مع أتمتة بناء الحزمة سحابياً عبر **GitHub Actions** من الهاتف مباشرةً دون الحاجة إلى حاسوب.

## المواصفات المستهدفة
* **الجهاز المستهدف:** Nokia Lumia 640 LTE (ARM 32-bit، 1GB RAM).
* **نظام التشغيل:** Windows 10 Mobile (`MinVersion: 10.0.14393.0`).
* **آلية العمل:** عنصر `WebView` يوجّه تلقائياً إلى `https://mbasic.facebook.com` مع ضبط `User-Agent` للموبايل وحقن تنسيق CSS خفيف لتقليل استهلاك الذاكرة وتحسين عرض الصفحة.
* **بناء الحزمة:** عبر GitHub Actions على `windows-latest` باستخدام MSBuild لإنتاج حزمة `APPX` لمعمارية `ARM`.

## هيكل المشروع
```text
├── .github/
│   └── workflows/
│       └── build.yml          # سير عمل البناء التلقائي ورفع Artifact
├── LumiaLiteBrowser.csproj    # إعدادات مشروع UWP ومعمارية ARM
├── Package.appxmanifest       # هوية التطبيق، الصلاحيات، وتوافق الأجهزة
├── App.xaml                   # تعريف التطبيق والمظهر
├── App.xaml.cs                # دورة حياة التطبيق وتشغيل النافذة الرئيسية
├── MainPage.xaml              # واجهة شريط العنوان، أزرار التنقل، وWebView
└── MainPage.xaml.cs           # منطق التصفح، زر الرجوع، وتعديلات الواجهة الخفيفة
