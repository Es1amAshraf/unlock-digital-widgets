# UNLOCK DIGITAL Desktop Widgets

<div align="center">

<a href="https://github.com/Es1amAshraf/unlock-digital-widgets/releases/latest"><img src="assets/badges/version.svg" alt="Version 1.5.0"></a>
<a href="https://learn.microsoft.com/en-us/powershell/"><img src="assets/badges/powershell.svg" alt="PowerShell 5.1+"></a>
<a href="https://www.microsoft.com/windows"><img src="assets/badges/platform.svg" alt="Windows 10 | 11"></a>
<a href="LICENSE"><img src="assets/badges/license.svg" alt="License MIT"></a>

<br><br>

**[English](#-english-documentation)** • **[العربية](#-التوثيق-بالعربية)**

<br>

**A modern, lightweight, glassmorphic desktop customization & widgets suite built natively for Windows 10 & 11.**  
**حزمة ويدجتس سطح مكتب زجاجية متكاملة واحترافية لنظام ويندوز 10 و 11.**

<br>

<img src="assets/screenshots/showcase.png" alt="UNLOCK DIGITAL Desktop Widgets Showcase" width="100%">

</div>

---

## 📸 Screenshots | لقطات من النظام

| Widgets Manager | Dock Apps Manager |
| :---: | :---: |
| <img src="assets/screenshots/widgets-manager-preview.png" alt="Widgets Manager" width="420"> | <img src="assets/screenshots/manager-preview.png" alt="Dock Apps Manager" width="420"> |

| System HUD | Music & Visualizer | Weather & Prayer |
| :---: | :---: | :---: |
| <img src="assets/screenshots/hud-preview.png" alt="System HUD" width="260"> | <img src="assets/screenshots/music-preview.png" alt="Music Widget" width="260"> | <img src="assets/screenshots/weather-preview.png" alt="Weather & Prayer" width="260"> |

| Calendar | Focus Timer | Quick Notes |
| :---: | :---: | :---: |
| <img src="assets/screenshots/calendar-preview.png" alt="Calendar" width="260"> | <img src="assets/screenshots/focus-preview.png" alt="Focus Timer" width="260"> | <img src="assets/screenshots/notes-preview.png" alt="Quick Notes" width="260"> |

<div align="center">
  <p><strong>Glass Dock with Downloads Stack & Recycle Bin</strong></p>
  <img src="assets/screenshots/dock-preview.png" alt="Glass Dock Preview" width="85%">
</div>

---

# 🇬🇧 English Documentation

## 🌟 Key Features

1. **Desktop Boxes & Folder Portals (iTop Pro Style):**
   - Create floating glassmorphic boxes on your desktop that mirror any folder with native icons, live search filtering, collapse (`▾`/`▸`), and position locking.
   - **1-Click Auto-Organizer:** Automatically organizes desktop items into 3 smart boxes (*Apps & Shortcuts*, *Desktop Folders*, *Docs & Media*) without moving or deleting your original files.
   - **Private PIN Lock Box:** Protect sensitive folder boxes with SHA-256 encrypted PIN/password lock.

2. **Quick Search Spotlight (`Alt + Space`):**
   - Instant floating search bar to launch Start Menu & Dock apps, find Desktop/Documents/Downloads files, run widget commands, or evaluate quick math (`25*4`).

3. **Clean Desktop Mode (`Alt + H`) & Layout Backup:**
   - Hide/restore all widgets and boxes in one click (`Alt + H`), and export/import your full layout (`widgets.json`) anytime.

4. **Dynamic Island (Media Pill):**
   - Floating top-center capsule displaying live track changes, volume/system alerts, and animated audio waves with smooth auto-hide.

5. **macOS-Style Glass Dock & Stacks:**
   - Smooth hover magnification, running-app dot indicators, drag-and-drop pinning, **Downloads Stack**, and **Interactive Recycle Bin** with live item count badge.

6. **System HUD & Productivity Suite:**
   - **System HUD:** Live CPU, RAM, Disk, Network Rx/Tx graph, Ping, Local & Public IP (with privacy masking).
   - **Music & Live Audio Visualizer:** Native Windows SMTC + smart browser media detection with 16-bar real-time visualizer and album art.
   - **Weather & Prayer Times:** Live weather via Open-Meteo + accurate Cairo prayer times & Hijri date.
   - **Productivity:** Digital Clock, Interactive Monthly Calendar, 25/5 Pomodoro Focus Timer, and Auto-Saving Quick Notes (`notes.txt`).

## 🎨 Appearance & Profiles

- **5 Glass Themes:** Midnight, Ocean, Amethyst, Ember, Graphite.
- **Opacity & Scale:** Fine-grained opacity (`55%–100%`) and widget scaling (`85%`, `100%`, `115%`).
- **Built-in Profiles:** `Work`, `Focus`, `Night`, `Game`.
- **Smart Modes:** Fullscreen auto-hide for games/videos & Low-Power mode for battery saving.

## 🚀 Quick Installation

1. Download the latest release from [GitHub Releases](../../releases) (`UNLOCK-DIGITAL-Widgets-v1.5.0.zip`) and extract it.
2. Choose the installer matching your Windows version:
   - **Windows 10 (Native C# WPF Installer):** Double-click **`Setup-Win10.exe`** (native glassmorphic setup wizard).
   - **Windows 11 (SmartScreen-Friendly Script Installer):** Double-click **`Install-Win11.bat`** (launches the WPF setup directly via script to avoid Windows 11 unsigned-EXE SmartScreen blocks).
3. **Requirements:** Windows 10 / 11 • PowerShell 5.1 (built-in) • .NET Framework 4.7.2+ • No Admin rights required.

## 📁 Project Structure

```text
unlock-digital-widgets/
├── ProDesktopWidgets.ps1      # Core engine (Widgets, Dock, Dynamic Island, Folder Portals, Spotlight)
├── ProDesktopWidgets.vbs      # Silent background launcher (zero console flash)
├── Set-ProDesktop.ps1         # Automated desktop & taskbar setup
├── New-*-Wallpaper.ps1        # 4K glassmorphic wallpaper generators
├── src/                       # C# WPF source files (UnlockDigitalWidgets.cs, SetupWin10.cs)
├── assets/                    # Local SVG badges & screenshots
└── packaging/                 # Installer & distribution builder (Build-Package.ps1, Install-Win11.bat)
```

---

# 🇪🇬 التوثيق بالعربية

## 🌟 المميزات الرئيسية

1. **صناديق سطح المكتب وبوابات المجلدات (بنمط iTop Pro):**
   - إنشاء صناديق زجاجية عائمة على سطح المكتب لعرض وفتح محتوى أي مجلد فوراً مع أيقونات النظام الأصلية، شريط بحث داخلي، وخاصية الطي (`▾`/`▸`) وقفل المكان.
   - **الترتيب التلقائي بضغطة واحدة:** فرز عناصر سطح المكتب تلقائياً في 3 صناديق ذكية (*البرامج والاختصارات*، *المجلدات*، *المستندات والوسائط*) بأمان تام دون نقل أو حذف ملفاتك الأصلية.
   - **صندوق خاص محمي برقم سري:** قفل أي صندوق بكلمة مرور/PIN مشفرة (`SHA-256`) لحماية ملفاتك الحساسة.

2. **البحث السريع (`Alt + Space`):**
   - شريط بحث عائم فوري لفتح تطبيقات Start Menu والـ Dock، البحث في ملفات Desktop و Documents و Downloads، تنفيذ أوامر النظام السريعة، وحاسبة رياضية مدمجة (`25*4`).

3. **وضع سطح المكتب النظيف (`Alt + H`) والنسخ الاحتياطي للتخطيط:**
   - إخفاء وإظهار جميع الويدجتس والصناديق بنقرة واحدة (`Alt + H`)، مع إمكانية حفظ واسترجاع تخطيطك الكامل في ملف JSON في أي وقت.

4. **الجزيرة التفاعلية (Dynamic Island):**
   - كبسولة علوية تفاعلية أعلى منتصف الشاشة لعرض المقاطع الصوتية والإشعارات مع أمواج صوتية متحركة وتلاشي تلقائي.

5. **الدوك الزجاجي ورفوف الوصول السريع (macOS-Style Dock & Stacks):**
   - شريط تطبيقات انسيابي أسفل الشاشة مع تكبير عند التمرير، مؤشرات البرامج المفتوحة، **Downloads Stack**، و**سلة مهملات تفاعلية** بعداد عناصر.

6. **شاشة المراقبة وأدوات الإنتاجية:**
   - **شاشة المراقبة (System HUD):** متابعة حية للمعالج والرام والقرص وسرعة الشبكة والبينج مع خيار إخفاء الـ IP.
   - **مشغل الموسيقى والمعادل الحي:** تحكم بالموسيقى من Spotify/YouTube/Anghami مع 16 عمود إيقاع متحرك وغلاف الألبوم.
   - **الطقس ومواقيت الصلاة:** حالة الطقس المباشرة ومواقيت الصلاة الدقيقة بالقاهرة والتاريخ الهجري.
   - **الإنتاجية:** ساعة رقمية، تقويم شهري تفاعلي، مؤقت تركيز 25/5، ومفكرة سريعة بحفظ تلقائي (`notes.txt`).

## 🎨 المظهر والتخصيص

- **5 ثيمات زجاجية:** Midnight, Ocean, Amethyst, Ember, Graphite.
- **الشفافية والحجم:** تحكم دقيق في الشفافية (`55%–100%`) وتكبير/تصغير الويدجتس (`85%`, `100%`, `115%`).
- **أوضاع مسبقة (Profiles):** `Work`, `Focus`, `Night`, `Game`.
- **أوضاع ذكية:** إخفاء تلقائي أثناء الألعاب والفيديو، ووضع توفير الطاقة.

## 🚀 التثبيت السريع

1. حمّل أحدث إصدار من [GitHub Releases](../../releases) (`UNLOCK-DIGITAL-Widgets-v1.5.0.zip`) وفك الضغط.
2. اختر المثبّت المناسب لنسخة الويندوز:
   - **لويندوز 10:** اضغط مرتين على **`Setup-Win10.exe`** (واجهة تثبيت C# WPF أصلية).
   - **لويندوز 11:** اضغط مرتين على **`Install-Win11.bat`** (لتفادي حظر SmartScreen للملفات التنفيذية غير الموقعة).
3. **المتطلبات:** Windows 10 أو 11 • PowerShell 5.1 (مدمج في ويندوز) • .NET Framework 4.7.2+ • بدون صلاحيات Administrator.

## 📁 هيكلة المشروع

```text
unlock-digital-widgets/
├── ProDesktopWidgets.ps1      # المحرك الرئيسي (الويدجتس، الدوك، الجزيرة التفاعلية، البوابات، البحث)
├── ProDesktopWidgets.vbs      # مشغّل صامت في الخلفية بدون نافذة Terminal
├── Set-ProDesktop.ps1         # إعداد وتنسيق سطح المكتب والـ Taskbar تلقائياً
├── New-*-Wallpaper.ps1        # مولدات خلفيات 4K زجاجية
├── src/                       # ملفات الكود المصدري C# WPF (UnlockDigitalWidgets.cs, SetupWin10.cs)
├── assets/                    # شارات SVG والصور المضمنة محلياً
└── packaging/                 # أدوات بناء الحزمة والمثبتات (Build-Package.ps1, Install-Win11.bat)
```

---

<div align="center">
Made with ❤️ by <a href="https://github.com/Es1amAshraf">Eslam Ashraf</a> • Licensed under <a href="LICENSE">MIT</a>
</div>
