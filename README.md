# UNLOCK DIGITAL Desktop Widgets

<div align="center">

<a href="https://github.com/Es1amAshraf/unlock-digital-widgets/releases/latest"><img src="assets/badges/version.svg" alt="Version 1.5.0"></a>
<a href="https://learn.microsoft.com/en-us/powershell/"><img src="assets/badges/powershell.svg" alt="PowerShell 5.1+"></a>
<a href="https://www.microsoft.com/windows"><img src="assets/badges/platform.svg" alt="Windows 10 | 11"></a>
<a href="LICENSE"><img src="assets/badges/license.svg" alt="License MIT"></a>

<br><br>

**حزمة ويدجتس سطح مكتب زجاجية متكاملة واحترافية لنظام ويندوز 10 و 11**  
A modern, lightweight, glassmorphic desktop customization & widgets suite built natively for Windows.

</div>

---

## 🆕 التحسينات الأخيرة على `main` (Post-v1.4.0 Updates)

- **تحسين دقة التقاط الوسائط (`SMTC`):** إضافة فلترة صارمة لتبويبات المتصفحات لمنع التقاط صفحات غير موسيقية مثل البريد (`Mail`)، مع حماية إضافية (`Null-Session Guard`) داخل `Get-NowPlaying` في [`ProDesktopWidgets.ps1`](ProDesktopWidgets.ps1) عند عدم وجود جلسة تشغيل فعالة.
- **تحميل أسرع للشارات:** تضمين أيقونات الشارات (`assets/badges/*.svg`) محلياً لعرض فوري بدون الاعتماد على خدمات خارجية.

---

## 🌟 المميزات الرئيسية (Features)

تتضمن الحزمة ويدجتس احترافية متكاملة مصممة بنمط زجاجي (Fluent Glass):

1. **صناديق سطح المكتب وبوابات المجلدات (Folder Portals & Smart Auto-Organizer) 🆕:**
   - إنشاء صناديق زجاجية عائمة على سطح المكتب لعرض وفتح محتوى أي مجلد فوراً مع شريط بحث داخلي وخاصية الطي (Collapse).
   - **الترتيب التلقائي بضغطة واحدة (1-Click Auto-Organizer):** فرز ملفات سطح المكتب تلقائياً في صناديق ذكية (البرامج والاختصارات، المجلدات، المستندات والوسائط).
   - **صندوق خاص محمي برقم سري (Private PIN Lock Box):** إمكانية قفل أي صندوق بكلمة مرور مشفرة (SHA-256) لحماية ملفاتك الحساسة.

2. **البحث السريع (Quick Search Spotlight — `Alt + Space`) 🆕:**
   - شريط بحث عائم فوري للوصول إلى التطبيقات، الملفات، أوامر النظام، وحاسبة رياضية مدمجة.

3. **وضع سطح المكتب النظيف والنسخ الاحتياطي (Clean Desktop & Layout Backup) 🆕:**
   - **Clean Desktop (`Alt + H`):** إخفاء وإظهار جميع الويدجتس والصناديق بنقرة واحدة.
   - **Layout Backup & Restore:** حفظ واسترجاع تخطيط الويدجتس والصناديق والثيمات في ملف JSON.

4. **الجزيرة التفاعلية (Dynamic Island / Media Pill):**
   - كبسولة علوية انسيابية عائمة أعلى منتصف الشاشة (مستوحاة من iOS و ModernFlyouts).
   - إشعارات تفاعلية لمستوى الصوت، تبديل المقاطع الموسيقية، حالة شحن البطارية وفتح التطبيقات.
   - موجات صوتية نابضة بالذكاء الحركي مع تلاشي ناعم وتلقائي بعد 4 ثوانٍ.

2. **الدوك الزجاجي و Stacks الرفوف (macOS-style Dock & Stacks):**
   - شريط تطبيقات انسيابي أسفل الشاشة مع تأثيرات التكبير والتفاعل (Hover Magnification).
   - **Downloads Stack:** استعراض أحدث الملفات المحملة وقائمة الملفات بضغطة واحدة مع أيقوناتها الأصلية.
   - **سلة المهملات التفاعلية (Recycle Bin):** عداد شارات ذكي لعدد العناصر المحذوفة، مع إمكانية إفراغ السلة بنقرة واحدة.
   - إمكانية إضافة وسحب وترتيب التطبيقات بسهولة، مع مؤشرات النقاط للبرامج المفتوحة حالياً وبقاؤه خلف النوافذ النشطة.

3. **شاشة المراقبة اللحظية (System HUD):**
   - متابعة حية لمعدل استهلاك المعالج (CPU)، والذاكرة العشوائية (RAM)، وسرعة نقل الشبكة (Rx / Tx).
   - قياس معدل الاستجابة اللحظي (Ping)، وعرض الـ IP الداخلي والخارجي مع خيار الحجب للأمان.

4. **الساعة الرقمية (Digital Clock):**
   - تصميم زجاجي أنيق مع الثواني، والتاريخ الميلادي، وشارة يوم الأسبوع، ودعم نظام 12/24 ساعة.

5. **الطقس ومواقيت الصلاة الدقيقة (Weather & Cairo Prayer Times):**
   - جلب مباشر لبيانات الطقس (درجة الحرارة، نسبة الرطوبة، وحالة الجو) عبر Open-Meteo.
   - حساب دقيق لمواقيت الصلاة الخمس بالقاهرة (هيئة المساحة المصرية - طريقة 5) مع التاريخ الهجري.
   - محرك جلب بيانات غير متزامن (C# Async) لضمان ثبات النظام بنسبة 100% دون استهلاك موارد.

6. **ويدجت الموسيقى مع معادل حي (Music & Live Audio Visualizer):**
   - **Live Audio Visualizer:** 16 عموداً متحركاً متناغماً مع الإيقاع ينبض في الوقت الفعلي أثناء تشغيل المقاطع الصوتية.
   - ربط مباشر بنظام الوسائط في ويندوز (SMTC) للتحكم في (Spotify, Anghami, YouTube, والمتصفحات) مع استثناء التبويبات غير الصوتية.
   - استخراج غلاف الألبوم بدقة عالية، وعرض اسم الفنان والتراك مع شريط التقدم والتحكم الكامل.

7. **التقويم الشهري التفاعلي (Interactive Calendar):**
   - استعراض الشهر الحالي مع تمييز اليوم النشط وإمكانية التنقل السريع بين الشهور.

8. **مؤقّت التركيز (Focus Pomodoro Timer):**
   - نظام إنتاجية 25 دقيقة عمل و 5 دقائق استراحة مع تنبيهات عند الانتهاء.

9. **الملاحظات السريعة (Quick Notes):**
   - مفكرة زجاجية عائمة تدعم الحفظ التلقائي الفوري (`notes.txt`)، وعداد الحروف، والتحريك السلس بالماوس مع قائمة كليك يمين متكاملة.

---

## 📁 هيكلة المشروع (Project Structure)

```text
unlock-digital-widgets/
├── ProDesktopWidgets.ps1      # المحرك الرئيسي للويدجتس والجزيرة التفاعلية والدوك
├── ProDesktopWidgets.vbs      # مشغل صامت في الخلفية بدون نافذة Terminal
├── Set-ProDesktop.ps1         # إعداد وتنسيق سطح المكتب والـ Taskbar تلقائياً
├── New-ProWallpaper.ps1       # مولد خلفيات 4K ديناميكية (Pro)
├── New-LuxWallpaper.ps1       # مولد خلفيات زجاجية فاخرة (Lux)
├── New-Win11Wallpaper.ps1     # مولد خلفيات بنمط Windows 11 Bloom
├── assets/                    # الأيقونات وشارات SVG المضمنة محلياً
└── packaging/                 # سكربت بناء حزمة التوزيع (Build-Package.ps1) والمثبت
```

---

## 🎨 قسم المظهر والتخصيص (Appearance & Profiles)

تحكم كامل من خلال نافذة **Widgets Manager**:
- **5 ثيمات زجاجية:** Midnight (الافتراضي)، Slate، AMOLED، Amber، Cyan.
- **مستوى الشفافية (Opacity):** تحكم دقيق من 55% إلى 100%.
- **تحجيم الويدجتس (Scale):** خيارات تكبير وتصغير (85%, 100%, 115%).
- **أوضاع مسبقة (Profiles):** **Work**, **Focus**, **Night**, **Game**.
- **وضع توفير الطاقة (Low-Power Mode):** تقليل دورة تحديث الـ HUD للحفاظ على طاقة البطارية.
- **قفل وتحريك المواقع:** إمكانية سحب أي ويدجت وقفل مكانه على الشاشة.

---

## 💻 متطلبات التشغيل (Requirements)

- **نظام التشغيل:** Windows 10 أو Windows 11 (64-bit / ARM64).
- **البيئة البرمجية:** Windows PowerShell 5.1 (مثبت مسبقاً في ويندوز) + .NET Framework 4.7.2+.
- **الصلاحيات:** لا يتطلب صلاحيات مسؤول (Administrator).
- **الاتصال:** يعمل محلياً بالكامل دون الحاجة لاتصال بالإنترنت (عدا جلب الطقس).

---

## 🚀 التثبيت السريع (Quick Installation)

1. حمّل أحدث حزمة تثبيت من [GitHub Releases](../../releases).
2. فك ضغط الملف المضغوط `UNLOCK-DIGITAL-Widgets-v1.5.0.zip`.
3. اضغط مرتين على `Install.cmd`.
4. حدد خياراتك المفضلة واضغط **Install**.
5. ستعمل الويدجتس فوراً وستجد اختصارات التحكم في قائمة Start Menu تحت مجلد `UNLOCK DIGITAL`.

---

## 🛠️ البناء من المصدر (Building from Source)

```powershell
# استنساخ المستودع
git clone https://github.com/Es1amAshraf/unlock-digital-widgets.git
cd unlock-digital-widgets

# تشغيل سكربت البناء
powershell -ExecutionPolicy Bypass -File .\packaging\Build-Package.ps1
```
سيتم توليد ملف الحزمة المضغوطة تلقائياً داخل مجلد `dist/`.

---

## 📄 الترخيص (License)

هذا المشروع مرخص تحت رخصة [MIT License](LICENSE).  
جميع الحقوق محفوظة لـ **UNLOCK DIGITAL**.
