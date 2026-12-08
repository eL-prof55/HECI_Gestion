; Installateur de HECI Gestion — à compiler avec Inno Setup 6.3 ou plus récent (Inno Setup 7 conseillé).
; Avant de compiler : publier l'application (voir Construire_installateur.bat).

#define NomApplication "HECI Gestion"
#define VersionApplication "1.0.0"
#define EditeurApplication "HECI Paris-Montréal Yaoundé"
#define NomExecutable "HECI_Gestion.Presentation.exe"
#define DossierPublication "..\HECI_Gestion.Presentation\bin\Publication\win-x64"
#define FichierIcone "..\HECI_Gestion.Presentation\Ressources\Icones\HeciGestion.ico"

[Setup]
; Cet identifiant ne doit JAMAIS changer : c'est grâce à lui que les mises à jour remplacent l'ancienne version.
AppId={{8FDC21C2-C237-416D-B487-5F359EE6CBB9}
AppName={#NomApplication}
AppVersion={#VersionApplication}
AppVerName={#NomApplication} {#VersionApplication}
AppPublisher={#EditeurApplication}
VersionInfoVersion={#VersionApplication}
DefaultDirName={autopf}\{#NomApplication}
DefaultGroupName={#NomApplication}
DisableProgramGroupPage=yes
PrivilegesRequired=admin
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0
SetupIconFile={#FichierIcone}
UninstallDisplayIcon={app}\{#NomExecutable}
UninstallDisplayName={#NomApplication}
WizardStyle=modern
Compression=lzma2/ultra64
SolidCompression=yes
OutputDir=Sortie
OutputBaseFilename=Installation_HECI_Gestion_{#VersionApplication}
; Empêche l'installation ou la désinstallation pendant que l'application est ouverte (même verrou que App.xaml.cs).
AppMutex=HECI_Gestion_V3_SingleInstance,Global\HECI_Gestion_V3_SingleInstance

[Languages]
Name: "french"; MessagesFile: "compiler:Languages\French.isl"

[Tasks]
Name: "iconebureau"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Dirs]
; Données de l'école (base, sauvegardes, photos, journaux) : modifiables par tous les comptes du poste,
; et jamais supprimées à la désinstallation.
Name: "{commonappdata}\{#NomApplication}"; Permissions: users-modify; Flags: uninsneveruninstall

[Files]
Source: "{#DossierPublication}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#NomApplication}"; Filename: "{app}\{#NomExecutable}"
Name: "{autodesktop}\{#NomApplication}"; Filename: "{app}\{#NomExecutable}"; Tasks: iconebureau

[Run]
Filename: "{app}\{#NomExecutable}"; Description: "{cm:LaunchProgram,{#NomApplication}}"; Flags: nowait postinstall skipifsilent runasoriginaluser
