; Apartman Yönetim Sistemi - Inno Setup kurulum betiği
; Doğrudan değil, derle.ps1 üzerinden derlenir (önce uygulamayı publish klasörüne yayınlar).

#define UygulamaAdi "Apartman Yönetim Sistemi"
#define Surum "1.0.0"
#define Yayinci "YMH219 Dönem Projesi"
#define ExeAdi "ApartmanYonetim.UI.exe"

[Setup]
; AppId değişirse Windows programı farklı bir uygulama sanır; sürüm yükseltmelerinde aynı kalmalıdır.
AppId={{6E0B7A52-3C1D-4F7E-9A54-D28B61C0F3A7}
AppName={#UygulamaAdi}
AppVersion={#Surum}
AppVerName={#UygulamaAdi} {#Surum}
AppPublisher={#Yayinci}
VersionInfoVersion={#Surum}
VersionInfoProductName={#UygulamaAdi}
VersionInfoDescription={#UygulamaAdi} Kurulumu

; Yönetici izni istemez, yalnızca geçerli kullanıcı için kurulur.
PrivilegesRequired=lowest
DefaultDirName={autopf}\ApartmanYonetim
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0

; Karşılama ve klasör sayfaları her kurulumda gösterilir.
DisableWelcomePage=no
DisableDirPage=no
DisableProgramGroupPage=yes

WizardStyle=modern
SetupIconFile=..\src\ApartmanYonetim.UI\apartman.ico
UninstallDisplayIcon={app}\{#ExeAdi}
UninstallDisplayName={#UygulamaAdi}
Compression=lzma2/max
SolidCompression=yes
OutputDir=cikti
OutputBaseFilename=ApartmanYonetimKurulum

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

; Inno Setup'ın Türkçe dosyasındaki bir yazım hatası ve "Kur" yerine "Sonraki" diyen metin düzeltilir.
[Messages]
SelectDirBrowseLabel=İlerlemek için Sonraki üzerine tıklayın. Farklı bir klasör seçmek için Göz at üzerine tıklayın.
ReadyLabel2a=Kuruluma başlamak için Kur üzerine, ayarları gözden geçirip değiştirmek için Önceki üzerine tıklayın.
ReadyLabel2b=Kuruluma başlamak için Kur üzerine tıklayın.

[Tasks]
Name: "masaustu"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#UygulamaAdi}"; Filename: "{app}\{#ExeAdi}"
Name: "{autodesktop}\{#UygulamaAdi}"; Filename: "{app}\{#ExeAdi}"; Tasks: masaustu

[Run]
Filename: "{app}\{#ExeAdi}"; Description: "{cm:LaunchProgram,{#UygulamaAdi}}"; Flags: nowait postinstall skipifsilent

; Kaldırma sırasında %LocalAppData%\ApartmanYonetim içindeki veritabanı bilerek silinmez.
