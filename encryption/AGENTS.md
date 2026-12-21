---
name: encryption
description: C# examples for encryption using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - encryption

> **Encryption** in PDF using C# / .NET -- **31** verified, compile-tested examples for **Aspose.PDF for .NET** 26.12.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **encryption** category.
This folder contains standalone C# examples for encryption operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **encryption**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf;` (31/31 files) ← category-specific
- `using Aspose.Pdf.Security;` (14/31 files)
- `using Aspose.Pdf.Text;` (2/31 files)
- `using System;` (31/31 files)
- `using System.IO;` (29/31 files)
- `using System.Text.Json;` (2/31 files)

## Common Code Pattern

Most files follow this pattern:

```csharp
using (Document doc = new Document("input.pdf"))
{
    // ... operations ...
    doc.Save("output.pdf");
}
```

## Files in this folder

| File | Title | Key APIs | Description |
|------|-------|----------|-------------|
| [change-pdf-passwords](./change-pdf-passwords.cs) | Change Pdf Passwords |  | Change Pdf Passwords |
| [change-pdf-passwords__v3](./change-pdf-passwords__v3.cs) | Change PDF Owner and User Passwords | `Document`, `Permissions`, `Encrypt` | Demonstrates opening an encrypted PDF with the existing owner password, assigning new user and ow... |
| [check-pdf-encryption-and-generate-json-report](./check-pdf-encryption-and-generate-json-report.cs) | Check PDF Encryption and Generate JSON Report | `Document`, `IsEncrypted`, `InvalidPasswordException` | The example loads a PDF using Aspose.Pdf, determines whether it is encrypted, and creates a JSON ... |
| [check-pdf-encryption-status](./check-pdf-encryption-status.cs) | Check PDF Encryption Status | `Document`, `InvalidPasswordException` | Loads a PDF file, determines whether it is encrypted by attempting to open it without a password,... |
| [check-pdf-requires-open-password](./check-pdf-requires-open-password.cs) | Check if PDF Requires an Open Password | `Document`, `InvalidPasswordException` | Demonstrates how to load a PDF with Aspose.Pdf, detect whether it is protected by an open passwor... |
| [create-pdf-no-permissions-rc4-128](./create-pdf-no-permissions-rc4-128.cs) | Create Pdf No Permissions Rc4 128 |  | Create Pdf No Permissions Rc4 128 |
| [encrypt-pdf-aes128-forbid-all](./encrypt-pdf-aes128-forbid-all.cs) | Encrypt PDF with AES-128 and forbid all permissions | `Document`, `Encrypt`, `Save` | The example opens an existing PDF, applies AES-128 encryption with no user or owner password, dis... |
| [encrypt-pdf-aes128-forbid-all__v2](./encrypt-pdf-aes128-forbid-all__v2.cs) | Encrypt PDF with AES‑128 and No Permissions | `Document`, `Permissions`, `CryptoAlgorithm` | Demonstrates how to load a PDF, apply AES‑128 encryption with a user and owner password, forbid a... |
| [encrypt-pdf-aes128-no-permissions](./encrypt-pdf-aes128-no-permissions.cs) | Encrypt Pdf Aes128 No Permissions |  | Encrypt Pdf Aes128 No Permissions |
| [encrypt-pdf-aes128-no-privileges](./encrypt-pdf-aes128-no-privileges.cs) | Encrypt Pdf Aes128 No Privileges |  | Encrypt Pdf Aes128 No Privileges |
| [encrypt-pdf-aes128-screen-reader-permission](./encrypt-pdf-aes128-screen-reader-permission.cs) | Encrypt PDF with AES‑128 and Screen Reader Permission | `Document`, `Encrypt`, `Save` | The example loads a PDF, applies password protection using AES‑128 encryption, enables the screen... |
| [encrypt-pdf-aes128-with-permissions](./encrypt-pdf-aes128-with-permissions.cs) | Encrypt Pdf Aes128 With Permissions |  | Encrypt Pdf Aes128 With Permissions |
| [encrypt-pdf-aes256-no-permissions](./encrypt-pdf-aes256-no-permissions.cs) | Encrypt Pdf Aes256 No Permissions |  | Encrypt Pdf Aes256 No Permissions |
| [encrypt-pdf-allow-screen-readers](./encrypt-pdf-allow-screen-readers.cs) | Encrypt PDF for Screen Readers with AES‑128 | `Document`, `Page`, `TextFragment` | Demonstrates creating a PDF, granting screen‑reader permission, encrypting it with user and owner... |
| [encrypt-pdf-forbid-all-permissions-aes128](./encrypt-pdf-forbid-all-permissions-aes128.cs) | Encrypt Pdf Forbid All Permissions Aes128 |  | Encrypt Pdf Forbid All Permissions Aes128 |
| [encrypt-pdf-rc4-128-forbid-all](./encrypt-pdf-rc4-128-forbid-all.cs) | Encrypt PDF with RC4 128‑bit and forbid all permissions | `Document`, `Encrypt`, `CryptoAlgorithm` | Shows how to load a PDF, apply RC4 128‑bit encryption with user and owner passwords, and disable ... |
| [encrypt-pdf-rc4-128-screen-reader-permission](./encrypt-pdf-rc4-128-screen-reader-permission.cs) | Encrypt Pdf Rc4 128 Screen Reader Permission |  | Encrypt Pdf Rc4 128 Screen Reader Permission |
| [encrypt-pdf-rc4-40-forbid-all](./encrypt-pdf-rc4-40-forbid-all.cs) | Encrypt PDF with RC4 40‑bit and forbid all permissions | `Document`, `Encrypt`, `Permissions` | Demonstrates how to encrypt a PDF using Aspose.Pdf by setting user and owner passwords, applying ... |
| [encrypt-pdf-rc4-allow-screen-readers](./encrypt-pdf-rc4-allow-screen-readers.cs) | Encrypt PDF with RC4 128-bit and Allow Screen Readers | `Document`, `Permissions`, `CryptoAlgorithm` | The example opens an existing PDF without a password, encrypts it using RC4 128‑bit encryption, a... |
| [encrypt-pdf-rc4-no-permissions](./encrypt-pdf-rc4-no-permissions.cs) | Encrypt Pdf Rc4 No Permissions |  | Encrypt Pdf Rc4 No Permissions |
| [encrypt-pdf-rc4-no-privileges](./encrypt-pdf-rc4-no-privileges.cs) | Encrypt PDF with RC4 128-bit without Changing Permissions | `Document`, `Permissions`, `Encrypt` | Shows how to load a PDF, apply RC4 128‑bit encryption with user and owner passwords while keeping... |
| [encrypt-pdf-rc4x128-no-permissions](./encrypt-pdf-rc4x128-no-permissions.cs) | Encrypt Pdf Rc4X128 No Permissions |  | Encrypt Pdf Rc4X128 No Permissions |
| [encrypt-pdf-with-owner-password-no-permissions](./encrypt-pdf-with-owner-password-no-permissions.cs) | Encrypt PDF with Owner Password and Forbid All Permissions | `Document`, `Encrypt`, `CryptoAlgorithm` | The example opens an existing PDF using its owner password, applies AES‑256 encryption with a use... |
| [encrypt-pdf-with-screen-reader-permission](./encrypt-pdf-with-screen-reader-permission.cs) | Encrypt PDF with RC4 and Screen Reader Permission | `Document`, `Encrypt`, `Save` | The example opens an existing PDF, applies password protection using RC4 128‑bit encryption, enab... |
| [encrypt-pdf-with-user-owner-passwords](./encrypt-pdf-with-user-owner-passwords.cs) | Encrypt Pdf With User Owner Passwords |  | Encrypt Pdf With User Owner Passwords |
| [identify-pdf-password-type-report](./identify-pdf-password-type-report.cs) | Identify Pdf Password Type Report |  | Identify Pdf Password Type Report |
| [re-encrypt-pdf-aes128-preserve-passwords](./re-encrypt-pdf-aes128-preserve-passwords.cs) | Re Encrypt Pdf Aes128 Preserve Passwords |  | Re Encrypt Pdf Aes128 Preserve Passwords |
| [re-encrypt-pdf-new-owner-aes128](./re-encrypt-pdf-new-owner-aes128.cs) | Re‑encrypt PDF with New Owner Password (AES‑128) | `Document`, `Permissions`, `CryptoAlgorithm` | Opens an existing password‑protected PDF, changes the owner password using AES‑128 encryption, an... |
| [re-encrypt-pdf-rc4-128](./re-encrypt-pdf-rc4-128.cs) | Re‑encrypt PDF with New Passwords Using RC4 128‑bit | `Document`, `Permissions`, `CryptoAlgorithm` | The example opens a password‑protected PDF, assigns new user and owner passwords, sets basic perm... |
| [re-encrypt-pdf-rc4x128](./re-encrypt-pdf-rc4x128.cs) | Encrypt PDF with Owner and User Passwords (RC4 128-bit) | `Document`, `Permissions`, `CryptoAlgorithm` | The example opens an existing PDF using its owner password, applies encryption with a user passwo... |
| ... | | | *and 1 more files* |

## Category Statistics
- Total examples: 31

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for encryption patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-20 | Run: `20261220_232235_45333c`
<!-- AUTOGENERATED:END -->
