# Employee Management MAUI — Build and Release Guide

## 1. Project Information

| Setting | Value |
|---|---|
| Project | EmployeeManagementMAUI |
| Framework | .NET MAUI 10 |
| Android Target Framework | `net10.0-android` |
| Application ID | `com.companyname.employeemanagementmaui` |
| Application Version | 1.0 |
| Android Version Code | 1 |
| Build Configuration | Release |
| Android Package Format | APK |

## 2. Development Environment

| Component | Installed Version |
|---|---|
| .NET SDK | 10.0.302 |
| Visual Studio | 18.8.12023.21 |
| Android workload | 36.1.43 |
| iOS workload | 26.5.10284 |
| MacCatalyst workload | 26.5.10284 |
| MAUI Windows workload | 10.0.20 |
| Java | Microsoft OpenJDK 21.0.8 |
| Android Build Tools | 36.0.0 |

Android SDK location:

`C:\Program Files (x86)\Android\android-sdk`

## 3. Android Release Signing Configuration

A dedicated Android release keystore was created.

| Setting | Value |
|---|---|
| Keystore | `C:\AndroidSigning\employee-management-release.jks` |
| Key Alias | `employee-management` |
| Key Algorithm | RSA |
| Key Size | 2048 bits |
| Validity | 10,000 days |

**Security precautions:**
- Never commit the `.jks` file or its passwords to source control.
- Keep a secure backup of the keystore.
- Store passwords securely.
- Do not share signing credentials.
- Losing the signing key may affect future application updates.

The keystore password is supplied through the `AndroidSigningPassword` environment variable rather than being written directly in the project file.

### Set the signing password

Run this in PowerShell:

```powershell
$securePassword = Read-Host "Enter your keystore password" -AsSecureString
$passwordPointer = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($securePassword)

try {
    $env:AndroidSigningPassword = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($passwordPointer)
}
finally {
    [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($passwordPointer)
    $securePassword.Dispose()
}
```

Verify that the variable exists:

```powershell
Test-Path Env:AndroidSigningPassword
```

Expected result: `True`.

## 4. Build Signed Android Release APK

Run the following command from the project directory:

```powershell
dotnet publish .\EmployeeManagementMAUI.csproj -f net10.0-android -c Release `
-p:AndroidKeyStore=true `
-p:AndroidSigningKeyStore=C:\AndroidSigning\employee-management-release.jks `
-p:AndroidSigningKeyAlias=employee-management `
-p:AndroidSigningKeyPass=env:AndroidSigningPassword `
-p:AndroidSigningStorePass=env:AndroidSigningPassword `
-p:AndroidPackageFormat=apk `
-v:normal
```

### Output location

```text
bin\Release\net10.0-android\publish\
```

Signed APK:

```text
com.companyname.employeemanagementmaui-Signed.apk
```

The successful build produced a signed APK of approximately 33 MB.

## 5. Verify APK Signature

Android SDK Build Tools 36.0.0 provides `apksigner`.

Run:

```powershell
& "C:\Program Files (x86)\Android\android-sdk\build-tools\36.0.0\apksigner.bat" verify --verbose --print-certs ".\bin\Release\net10.0-android\publish\com.companyname.employeemanagementmaui-Signed.apk"
```

### Verified result

- APK verification: Successful
- V1 signature: Verified
- V2 signature: Verified
- V3 signature: Verified
- Number of signers: 1
- Certificate algorithm: RSA
- Key size: 2048 bits

Certificate SHA-256 fingerprint:

```text
c688055c60c721f3b33bd56c0f6b3bed9310c08638187bad77151ce4cf30b8fa
```

V3.1, V4 and SourceStamp were not reported as verified. This did not prevent successful APK verification.

## 6. Install APK on Android Emulator

Check connected devices:

```powershell
& "C:\Program Files (x86)\Android\android-sdk\platform-tools\adb.exe" devices
```

Install the signed APK:

```powershell
& "C:\Program Files (x86)\Android\android-sdk\platform-tools\adb.exe" install -r ".\bin\Release\net10.0-android\publish\com.companyname.employeemanagementmaui-Signed.apk"
```

Launch the application:

```powershell
& "C:\Program Files (x86)\Android\android-sdk\platform-tools\adb.exe" shell monkey -p com.companyname.employeemanagementmaui 1
```

The signed Release APK was successfully installed on the Android emulator and launched.

## 7. iOS Signing and Provisioning

iOS release signing requires macOS with Xcode and an Apple Developer account.

### Prerequisites

- A Mac with a supported Xcode installation.
- Apple Developer Program membership for App Store distribution.
- An Apple App ID / bundle identifier.
- Apple development or distribution certificates.
- Appropriate provisioning profiles.

### Signing procedure

1. Configure the iOS bundle identifier.
2. Create the App ID in the Apple Developer portal.
3. Generate the required Apple development or distribution certificate.
4. Install the certificate and private key in macOS Keychain.
5. Create a development provisioning profile for device testing, or an App Store provisioning profile for distribution.
6. Install the provisioning profile on the Mac.
7. Configure signing identity, team, and provisioning profile in Visual Studio or the iOS project configuration.
8. Pair Visual Studio on Windows with the Mac, or build directly on the Mac.
9. Publish the iOS Release build:

```bash
dotnet publish -f net10.0-ios -c Release
```

10. Validate and distribute the resulting archive through App Store Connect and TestFlight.

**Current status:** iOS signing, provisioning, archive generation, and device testing have not yet been verified.

## 8. Release Testing

The signed Android Release APK was installed and launched on an emulator.

The user reported completing application feature testing, including the inspection interface and its main functionality.

The following areas should be separately recorded when their results are confirmed:

- Offline inspection access.
- Creating records while offline.
- Synchronization after restoring connectivity.
- Physical Android device testing.
- Release permission behaviour.

## 9. Remaining Store-Readiness Work

The application is not yet confirmed ready for public store distribution.

### Backend and security
- Replace the local mock JSON server with a deployed production backend.
- Configure HTTPS API endpoints.
- Remove Android cleartext HTTP traffic configuration.
- Implement real server-side authentication and authorization.
- Review secure token handling and session expiry.

### Android
- Generate and validate an Android App Bundle (AAB) for Google Play distribution.
- Confirm the required target Android API level.
- Finalize application branding, icon, and splash screen.
- Test on physical Android devices.
- Prepare Play Console listing, privacy policy, and Data safety declarations.

### iOS
- Complete Mac/Xcode signing and provisioning.
- Generate and validate an iOS archive.
- Test on physical iOS devices.
- Prepare App Store Connect listing and privacy disclosures.

### General
- Finalize privacy policy and data retention practices.
- Document camera and photo permissions.
- Complete production backend and synchronization testing.
- Review crash reporting, accessibility, and performance.
- Complete final release testing.

---

**Build status:** Signed Android Release APK successfully generated, signature verified, installed, and launched on an Android emulator.

**Distribution status:** Store readiness remains pending the items listed above.


## 10. GitHub Actions — Automated Android Build

### Overview

GitHub Actions automatically builds the Android Release APK whenever code is pushed to the GitHub repository.

**Workflow file:** `.github/workflows/android-build.yml`

### Workflow steps explained

1. **Checkout repository:** Downloads the latest source code from GitHub using `actions/checkout@v4`.

2. **Setup .NET:** Installs the .NET 10 SDK required to compile the MAUI application.

3. **Setup Java:** Installs Java 21, which is required by Android build tools.

4. **Setup Android SDK:** Configures the Android SDK and command-line tools on the GitHub runner.

5. **Install MAUI Android workload:** Installs the workload required to build the MAUI Android application.

6. **Prepare Android signing keystore:** Reads the Base64-encoded keystore from GitHub Secrets and decodes it into a temporary file on the runner.

7. **Publish signed Android APK:** Executes `dotnet publish` in Release configuration, using the keystore and signing credentials to generate a signed APK.

8. **Upload signed APK:** Uploads the generated APK as a GitHub Actions artifact using `actions/upload-artifact@v4`. The artifact is retained for 14 days.

### GitHub Secrets Configuration

The following repository secrets are required:

| Secret | Purpose |
|---|---|
| `ANDROID_KEYSTORE_BASE64` | Base64-encoded release keystore |
| `ANDROID_KEYSTORE_PASSWORD` | Keystore and signing key password |
| `ANDROID_KEY_ALIAS` | Signing alias: `employee-management` |

Secrets are configured under:

**GitHub Repository → Settings → Secrets and variables → Actions**

Signing credentials must not be committed to the repository or written directly into the workflow file.

### Workflow Trigger

The workflow uses:

```yaml
on:
  push:
```

This triggers an automated build whenever code is pushed to the repository.

### Downloading the APK

1. Open the repository on GitHub.
2. Navigate to the Actions tab.
3. Select the latest Android Release Build run.
4. Wait for the workflow to complete successfully.
5. Download the artifact named `EmployeeManagementMAUI-Android-Release`.

### Output

The workflow generates:

`com.companyname.employeemanagementmaui-Signed.apk`

The APK is available as a downloadable artifact for 14 days.

### Security Considerations

- Store signing credentials in GitHub Secrets.
- Never commit the `.jks` keystore to Git.
- The workflow uses a temporary runner file for signing.
- Restrict repository access and workflow permissions.
- Test the generated APK before distributing it.

**Status:** Workflow created and GitHub Secrets configured. First automated execution and artifact download are pending verification.