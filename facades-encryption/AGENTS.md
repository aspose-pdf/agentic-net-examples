---
name: facades-encryption
description: C# examples for facades-encryption using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - facades-encryption

> **Facades encryption** in PDF using C# / .NET -- **45** verified, compile-tested examples for **Aspose.PDF for .NET** 26.12.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **facades-encryption** category.
This folder contains standalone C# examples for facades-encryption operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **facades-encryption**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf;` (42/45 files) ← category-specific
- `using Aspose.Pdf.Facades;` (17/45 files)
- `using Aspose.Pdf.Security;` (4/45 files)
- `using System;` (45/45 files)
- `using System.IO;` (45/45 files)

## Common Code Pattern

Most files follow this pattern:

```csharp
Document doc = new Document("input.pdf");
// ... operations ...
doc.Save("output.pdf");
```

## Files in this folder

| File | Title | Key APIs | Description |
|------|-------|----------|-------------|
| [change-owner-password-of-encrypted-pdf](./change-owner-password-of-encrypted-pdf.cs) | Change Owner Password of Encrypted PDF | `Document`, `Encrypt`, `Save` | Demonstrates loading an encrypted PDF with the existing user password, preserving its permissions... |
| [change-owner-password-of-encrypted-pdf__v2](./change-owner-password-of-encrypted-pdf__v2.cs) | Change Owner Password of Encrypted PDF | `Document`, `Encrypt`, `CryptoAlgorithm` | Demonstrates loading an AES‑256 encrypted PDF with the existing user password, preserving its per... |
| [change-owner-password-of-encrypted-pdf__v3](./change-owner-password-of-encrypted-pdf__v3.cs) | Re‑encrypt PDF with New Owner Password | `Document`, `PdfFileInfo`, `Encrypt` | Loads an encrypted PDF, checks its encryption status, re‑encrypts it using the existing user pass... |
| [change-pdf-encryption-passwords](./change-pdf-encryption-passwords.cs) | Re‑protect Encrypted PDF with New Passwords | `PdfFileInfo`, `IsEncrypted`, `Document` | Demonstrates how to verify a PDF is encrypted, load it with the current user password, and re‑enc... |
| [change-pdf-password-aes-256](./change-pdf-password-aes-256.cs) | Re‑encrypt PDF with New Passwords and 256‑bit AES | `Document`, `Permissions`, `CryptoAlgorithm` | Loads an existing encrypted PDF, changes the user and owner passwords, enables printing, and save... |
| [change-pdf-password-disable-printing](./change-pdf-password-disable-printing.cs) | Change PDF Passwords and Disable Printing with 256‑Bit AES | `Document`, `Permissions`, `CryptoAlgorithm` | Loads an encrypted PDF, re‑encrypts it with new user and owner passwords using 256‑bit AES, and d... |
| [change-pdf-passwords-aes256](./change-pdf-passwords-aes256.cs) | Change PDF Password with 256‑bit AES Encryption | `PdfFileSecurity`, `BindPdf`, `DecryptFile` | Demonstrates loading an encrypted PDF, decrypting it with the existing user password, then re‑enc... |
| [change-pdf-passwords-enable-printing-aes256](./change-pdf-passwords-enable-printing-aes256.cs) | Change PDF Passwords with 256‑bit AES Encryption | `PdfFileSecurity`, `BindPdf`, `ChangePassword` | Loads an encrypted PDF, binds it to PdfFileSecurity, updates both user and owner passwords, enabl... |
| [change-pdf-passwords__v4](./change-pdf-passwords__v4.cs) | Change PDF Passwords Using Aspose.Pdf | `Document`, `ChangePasswords`, `Save` | Demonstrates opening an encrypted PDF with the owner password, changing its user and owner passwo... |
| [change-pdf-passwords__v5](./change-pdf-passwords__v5.cs) | Update PDF Passwords Using PdfFileSecurity | `PdfFileSecurity`, `BindPdf`, `DecryptFile` | Shows how to bind to an encrypted PDF, decrypt it with the owner password, set new user and owner... |
| [change-pdf-user-password-enable-print](./change-pdf-user-password-enable-print.cs) | Change PDF User Password and Enable Printing Permission | `Document`, `Permissions`, `CryptoAlgorithm` | Loads an encrypted PDF, changes its user password, sets the printing permission, and saves the up... |
| [change-pdf-user-password-enable-printing](./change-pdf-user-password-enable-printing.cs) | Change PDF User Password and Enable Printing while Preservin... | `Document`, `Encrypt`, `Permissions` | Loads an encrypted PDF, re‑encrypts it with a new user password, grants printing permission, and ... |
| [change-pdf-user-password-enable-printing__v2](./change-pdf-user-password-enable-printing__v2.cs) | Change PDF User Password and Enable Printing | `Document`, `Encrypt`, `Save` | Demonstrates loading an encrypted PDF, updating the user password, setting the Print permission, ... |
| [change-user-password-encrypted-pdf](./change-user-password-encrypted-pdf.cs) | Change User Password of an Encrypted PDF | `PdfFileInfo`, `Document`, `Encrypt` | Demonstrates how to verify that a PDF is encrypted, load it with the current user password, re‑en... |
| [change-user-password-encrypted-pdf__v2](./change-user-password-encrypted-pdf__v2.cs) | Change User Password of an Encrypted PDF | `PdfFileInfo`, `Document`, `Encrypt` | Shows how to verify that a PDF is encrypted, open it with the existing user password, replace the... |
| [change-user-password-of-encrypted-pdf__v2](./change-user-password-of-encrypted-pdf__v2.cs) | Update User Password of Encrypted PDF | `Document`, `Encrypt`, `Permissions` | Shows how to load an encrypted PDF, keep the existing owner password and permissions, change only... |
| [change-user-password-preserve-permissions](./change-user-password-preserve-permissions.cs) | Update User Password of Encrypted PDF While Preserving Permi... | `Document`, `Encrypt`, `Save` | Demonstrates loading an encrypted PDF with the owner password, retrieving its current permissions... |
| [check-pdf-encryption-status__v2](./check-pdf-encryption-status__v2.cs) | Check PDF Encryption Status | `PdfFileInfo`, `BindPdf`, `IsEncrypted` | Demonstrates how to load a PDF with Aspose.Pdf.Facades, bind it to PdfFileInfo, determine whether... |
| [check-pdf-encryption-status__v3](./check-pdf-encryption-status__v3.cs) | Check PDF Encryption Status and Generate Summary | `PdfFileInfo`, `BindPdf`, `IsEncrypted` | The example loads a PDF file, binds it to Aspose.Pdf.Facades.PdfFileInfo, checks whether the docu... |
| [encrypt-pdf-aes128-user-owner-password](./encrypt-pdf-aes128-user-owner-password.cs) | Encrypt PDF with User and Owner Password using AES‑128 | `Document`, `PdfFileInfo`, `Encrypt` | Loads a PDF, checks if it has an edit (owner) password, then encrypts the document with user pass... |
| [encrypt-pdf-aes256-forbid-all](./encrypt-pdf-aes256-forbid-all.cs) | Encrypt PDF with AES‑256 and Forbid All Permissions | `Document`, `Encrypt`, `CryptoAlgorithm` | Shows how to encrypt a PDF using AES‑256, set user and owner passwords, and disable all permissio... |
| [encrypt-pdf-aes256-screen-reader](./encrypt-pdf-aes256-screen-reader.cs) | Encrypt PDF with AES‑256 and Allow Screen Readers | `Document`, `Permissions`, `CryptoAlgorithm` | Loads a PDF, enables the screen‑reader permission, encrypts it with AES‑256 using user and owner ... |
| [encrypt-pdf-and-generate-security-report](./encrypt-pdf-and-generate-security-report.cs) | Inspect PDF Encryption and Extract Metadata | `Document`, `PdfException`, `InvalidPasswordException` | Demonstrates how to detect if a PDF is encrypted with Aspose.Pdf, open it using a password, read ... |
| [encrypt-pdf-forbid-all-permissions](./encrypt-pdf-forbid-all-permissions.cs) | Encrypt PDF with User/Owner Passwords and Forbid All Permiss... | `Document`, `Encrypt`, `Permissions` | Demonstrates loading a PDF, applying AES‑128 encryption with user and owner passwords, and disabl... |
| [encrypt-pdf-owner-password-no-permissions](./encrypt-pdf-owner-password-no-permissions.cs) | Encrypt PDF with Owner Password and No Permissions | `Document`, `Encrypt`, `Permissions` | Demonstrates loading a PDF, applying encryption with an owner password while forbidding all permi... |
| [encrypt-pdf-print-only-permission__v2](./encrypt-pdf-print-only-permission__v2.cs) | Encrypt PDF with Print‑Only Permission | `Document`, `Permissions`, `CryptoAlgorithm` | Demonstrates loading a PDF, applying user and owner passwords with AES‑256 encryption while allow... |
| [encrypt-pdf-rc4-128-no-permissions](./encrypt-pdf-rc4-128-no-permissions.cs) | Encrypt PDF with 128‑bit RC4 and No Permissions | `Document`, `Encrypt`, `CryptoAlgorithm` | Shows how to load a PDF, apply 128‑bit RC4 encryption with user and owner passwords, forbid all p... |
| [encrypt-pdf-rc4-check-open-password](./encrypt-pdf-rc4-check-open-password.cs) | Encrypt PDF with RC4 and Check Open Password | `PdfFileInfo`, `Document`, `Permissions` | Loads a PDF, determines whether it has an open password using PdfFileInfo, then encrypts the docu... |
| [encrypt-pdf-rc4-screen-reader-permission](./encrypt-pdf-rc4-screen-reader-permission.cs) | Encrypt PDF with RC4 and Allow Screen Readers | `Document`, `Encrypt`, `CryptoAlgorithm` | Demonstrates how to encrypt a PDF using 128‑bit RC4, set user and owner passwords, and enable the... |
| [encrypt-pdf-with-passwords-and-copy-permission](./encrypt-pdf-with-passwords-and-copy-permission.cs) | Encrypt PDF with Passwords and Permissions | `Document`, `Permissions`, `CryptoAlgorithm` | Demonstrates loading a PDF, applying password protection with user and owner passwords, granting ... |
| ... | | | *and 15 more files* |

## Category Statistics
- Total examples: 45

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for facades-encryption patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-31 | Run: `20261231_015307_46e310`
<!-- AUTOGENERATED:END -->
