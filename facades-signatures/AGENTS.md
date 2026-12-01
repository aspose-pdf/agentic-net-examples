---
name: facades-signatures
description: C# examples for facades-signatures using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - facades-signatures

> **Facades signatures** in PDF using C# / .NET -- **90** verified, compile-tested examples for **Aspose.PDF for .NET** 26.11.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **facades-signatures** category.
This folder contains standalone C# examples for facades-signatures operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **facades-signatures**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf.Facades;` (84/90 files) ← category-specific
- `using Aspose.Pdf.Forms;` (59/90 files) ← category-specific
- `using Aspose.Pdf;` (31/90 files)
- `using Aspose.Pdf.Text;` (2/90 files)
- `using Aspose.Pdf.Security;` (1/90 files)
- `using System;` (90/90 files)
- `using System.IO;` (90/90 files)
- `using System.Drawing;` (24/90 files)
- `using System.Collections.Generic;` (12/90 files)
- `using System.Linq;` (10/90 files)
- `using System.Security.Cryptography.X509Certificates;` (9/90 files)
- `using System.Globalization;` (4/90 files)
- `using System.Text;` (3/90 files)
- `using System.IO.Compression;` (1/90 files)
- `using System.Security.Cryptography;` (1/90 files)
- `using System.Text.Json;` (1/90 files)

## Files in this folder

| File | Title | Key APIs | Description |
|------|-------|----------|-------------|
| [add-invisible-pkcs1-signature-to-pdf](./add-invisible-pkcs1-signature-to-pdf.cs) | Add Invisible PKCS#1 Signature to PDF Page | `PdfFileSignature`, `BindPdf`, `Sign` | Demonstrates how to use Aspose.Pdf.Facades.PdfFileSignature to apply an invisible PKCS#1 digital ... |
| [add-invisible-pkcs7-detached-signature](./add-invisible-pkcs7-detached-signature.cs) | Add Invisible PKCS#7 Detached Signature to PDF | `PdfFileSignature`, `BindPdf`, `Sign` | Shows how to bind a PDF with Aspose.Pdf.Facades.PdfFileSignature, apply a PKCS#7 detached signatu... |
| [add-invisible-pkcs7-detached-signature__v2](./add-invisible-pkcs7-detached-signature__v2.cs) | Add Invisible PKCS#7 Detached Signature to PDF | `PdfFileSignature`, `PKCS7`, `SignatureCustomAppearance` | Demonstrates how to apply an invisible PKCS#7 detached digital signature on page five of a PDF us... |
| [add-invisible-pkcs7-signature-to-pdf](./add-invisible-pkcs7-signature-to-pdf.cs) | Add Invisible PKCS#7 Signature to PDF | `Document`, `SignatureField`, `PKCS7` | Demonstrates how to create an invisible signature field, apply a PKCS#7 signature from a .pfx cer... |
| [add-multiple-visible-signatures-to-pdf](./add-multiple-visible-signatures-to-pdf.cs) | Add Multiple Visible Signatures to a PDF using PdfFileSignat... | `PdfFileSignature`, `BindPdf`, `Sign` | Demonstrates how to bind a PDF, apply two visible digital signatures on different pages, and save... |
| [add-pkcs1-image-signature-to-pdf](./add-pkcs1-image-signature-to-pdf.cs) | Add PKCS#1 Image Signature to PDF | `PdfFileSignature`, `BindPdf`, `Sign` | Shows how to bind a PDF, create a PKCS#1 signature that uses an image as its visual appearance, a... |
| [add-pkcs7-detached-signature-to-pdf](./add-pkcs7-detached-signature-to-pdf.cs) | Add PKCS#7 Detached Signature to PDF on Specific Page | `PdfFileSignature`, `BindPdf`, `Sign` | Demonstrates how to bind a PDF, create a PKCS#7 detached signature, place a visible signature on ... |
| [add-pkcs7-digital-signature-to-pdf](./add-pkcs7-digital-signature-to-pdf.cs) | Add PKCS#7 Digital Signature with Contact Info to PDF | `PdfFileSignature`, `BindPdf`, `Sign` | Shows how to create a PKCS#7 signature, set reason, location, and contact information, apply it t... |
| [add-pkcs7-digital-signature-with-custom-appearance](./add-pkcs7-digital-signature-with-custom-appearance.cs) | Add PKCS#7 Digital Signature with Custom Appearance to PDF | `PdfFileSignature`, `PKCS7`, `SignatureCustomAppearance` | Demonstrates signing a PDF with a PKCS#7 certificate, setting custom reason, contact and location... |
| [add-pkcs7-digital-signature-with-image](./add-pkcs7-digital-signature-with-image.cs) | Add PKCS#7 Digital Signature with Image Appearance to PDF | `PdfFileSignature`, `PKCS7`, `BindPdf` | Demonstrates how to apply a PKCS#7 digital signature to a PDF using Aspose.Pdf, set a custom imag... |
| [add-second-pkcs1-signature-to-pdf](./add-second-pkcs1-signature-to-pdf.cs) | Add a Second PKCS#1 Signature to a PDF Page | `PdfFileSignature`, `BindPdf`, `Sign` | Shows how to add a visible PKCS#1 digital signature on page three of an existing PDF using Aspose... |
| [add-visible-pkcs7-detached-signature](./add-visible-pkcs7-detached-signature.cs) | Add Visible PKCS#7 Detached Signature with Image | `PdfFileSignature`, `PKCS7Detached`, `SignatureCustomAppearance` | Demonstrates how to apply a visible PKCS#7 detached digital signature to a PDF using Aspose.Pdf.F... |
| [add-visible-pkcs7-signature-to-pdf](./add-visible-pkcs7-signature-to-pdf.cs) | Add Visible PKCS#7 Signature to PDF | `Document`, `Rectangle`, `SignatureField` | Demonstrates how to create a visible PKCS#7 digital signature on the first page of a PDF using As... |
| [add-visible-pkcs7-signature-to-pdf__v2](./add-visible-pkcs7-signature-to-pdf__v2.cs) | Add Visible PKCS#7 Signature to PDF | `PdfFileSignature`, `PKCS7`, `BindPdf` | Shows how to bind a PDF, create a PKCS#7 digital signature, apply it as a visible signature with ... |
| [add-visible-pkcs7-signature](./add-visible-pkcs7-signature.cs) | Add Visible PKCS#7 Signature with Custom Appearance to PDF | `Document`, `PKCS7`, `SignatureField` | Demonstrates creating a PKCS#7 digital signature, customizing its visual appearance, placing it i... |
| [apply-pkcs1-digital-signature-to-pdf](./apply-pkcs1-digital-signature-to-pdf.cs) | Apply PKCS#1 Digital Signature to PDF with Reason and Locati... | `PdfFileSignature`, `PKCS1`, `BindPdf` | Demonstrates how to bind a PDF, create a PKCS#1 signature from a PFX file, add a visible signatur... |
| [apply-pkcs7-detached-signature](./apply-pkcs7-detached-signature.cs) | Apply PKCS#7 Detached Signature with Visual Appearance | `PdfFileSignature`, `BindPdf`, `Sign` | Demonstrates how to bind a PDF, define a 200x100 rectangle, apply a PKCS#7 detached digital signa... |
| [check-pdf-contains-digital-signature](./check-pdf-contains-digital-signature.cs) | Check if PDF Contains a Digital Signature | `PdfFileSignature`, `BindPdf`, `ContainsSignature` | Loads a PDF, binds it to Aspose.Pdf's PdfFileSignature facade, checks whether any digital signatu... |
| [check-pdf-digital-signature-json](./check-pdf-digital-signature-json.cs) | Check PDF for Digital Signature and Output Result to JSON | `PdfFileSignature`, `BindPdf`, `ContainsSignature` | Loads a PDF, binds it to Aspose.Pdf's signature handler, determines if any digital signatures are... |
| [check-pdf-for-digital-signature](./check-pdf-for-digital-signature.cs) | Check PDF for Digital Signature | `PdfFileSignature`, `BindPdf`, `ContainsSignature` | Shows how to bind a PDF with PdfFileSignature, use ContainsSignature to detect any digital signat... |
| [check-pdf-signed-without-name](./check-pdf-signed-without-name.cs) | Check if PDF Is Signed Without a Name | `Document`, `PdfFileSignature`, `BindPdf` | Loads a PDF, binds it to PdfFileSignature, retrieves all signature names, determines whether any ... |
| [create-pkcs1-digital-signature-pdf](./create-pkcs1-digital-signature-pdf.cs) | Create PKCS#1 Digital Signature for PDF using PdfFileSignatu... | `PdfFileSignature`, `BindPdf`, `Sign` | Demonstrates how to generate a PKCS#1 (PKCS#7) digital signature from a PFX certificate, apply it... |
| [digitally-sign-pdf-pkcs7-visible](./digitally-sign-pdf-pkcs7-visible.cs) | Digitally Sign PDF with Visible PKCS#7 Signature | `PdfFileSignature`, `BindPdf`, `Sign` | Demonstrates loading a PDF, creating a visible PKCS#7 digital signature using a PFX certificate, ... |
| [digitally-sign-pdf-with-logo](./digitally-sign-pdf-with-logo.cs) | Digitally Sign PDF with Visual Logo using PdfFileSignature | `PdfFileSignature`, `BindPdf`, `Sign` | Shows how to bind a PDF, set a logo image as the signature appearance, configure a PKCS#7 digital... |
| [digitally-sign-pdf-with-visible-pkcs1-signature](./digitally-sign-pdf-with-visible-pkcs1-signature.cs) | Digitally Sign PDF with Visible PKCS#1 Signature | `PdfFileSignature`, `PKCS1`, `BindPdf` | The example loads a PDF, creates a PKCS#1 digital signature using a PFX certificate, places a vis... |
| [extract-certificate-from-pdf-signature](./extract-certificate-from-pdf-signature.cs) | Extract Embedded Certificate from PDF Signature and Save as ... | `PdfFileSignature`, `BindPdf`, `ContainsSignature` | Demonstrates how to bind a PDF, locate its digital signatures, extract the embedded PKCS#12 certi... |
| [extract-digital-signature-certificates](./extract-digital-signature-certificates.cs) | Extract Digital Signature Certificates from PDF | `PdfFileSignature`, `BindPdf`, `GetSignatureNames` | Loads a signed PDF, iterates over all digital signature fields, extracts each embedded X.509 cert... |
| [extract-pdf-images-and-signature-names](./extract-pdf-images-and-signature-names.cs) | Extract PDF Images and List Signature Names into a ZIP | `PdfFileSignature`, `BindPdf`, `GetSignatureNames` | The example binds a PDF to the signature handler, lists all embedded signature names, extracts ev... |
| [extract-pdf-signature-certificates](./extract-pdf-signature-certificates.cs) | Extract and Save PDF Signature Certificates | `PdfFileSignature`, `BindPdf`, `GetSignatureNames` | Demonstrates how to bind a PDF with Aspose.Pdf.Facades.PdfFileSignature, enumerate all digital si... |
| [extract-pdf-signature-field-names](./extract-pdf-signature-field-names.cs) | Extract PDF Signature Field Names to Text File | `PdfFileSignature`, `BindPdf`, `GetSignatureNames` | Shows how to use Aspose.Pdf's PdfFileSignature to retrieve all signature field names from a PDF d... |
| ... | | | *and 60 more files* |

## Category Statistics
- Total examples: 90

## Category-Specific Tips

### Key API Surface
- `Aspose.Pdf.Document`
- `Aspose.Pdf.Facades.Algorithm`
- `Aspose.Pdf.Facades.DocMDPAccessPermissions`
- `Aspose.Pdf.Facades.DocMDPSignature`
- `Aspose.Pdf.Facades.DocumentPrivilege`
- `Aspose.Pdf.Facades.KeySize`
- `Aspose.Pdf.Facades.PKCS7`
- `Aspose.Pdf.Facades.PdfFileInfo`
- `Aspose.Pdf.Facades.PdfFileSecurity`
- `Aspose.Pdf.Facades.PdfFileSecurity.BindPdf`
- `Aspose.Pdf.Facades.PdfFileSecurity.EncryptFile`
- `Aspose.Pdf.Facades.PdfFileSecurity.Save`
- `Aspose.Pdf.Facades.PdfFileSignature`
- `Aspose.Pdf.Facades.PdfFileSignature.BindPdf`
- `Aspose.Pdf.Facades.PdfFileSignature.Certify`

### Rules
- Create a PdfFileInfo for {input_pdf} and read its IsEncrypted property to obtain a {bool} indicating whether the PDF is encrypted (password‑protected).
- Use PdfFileInfo instead of loading a full Document when only document metadata such as encryption status is needed.
- Instantiate PdfFileSecurity, call BindPdf({input_pdf}) to load the encrypted PDF, then invoke DecryptFile({string_literal}) with the owner password to decrypt it.
- After decryption, call Save({output_pdf}) on the PdfFileSecurity instance to write the unprotected PDF to disk.
- Instantiate {class} (PdfFileSecurity), call BindPdf({input_pdf}) to load the document, then invoke ChangePassword({owner_password}, {new_user_password}, {new_owner_password}) to set new passwords, and finally Save({output_pdf}) to write the protected file.

### Warnings
- DecryptFile requires the owner password; decryption with only a user password is not covered by this example.
- The example assumes the PDF is protected with an owner password; if the PDF has no password, an empty string may be required for the current owner password.
- PdfFileSecurity belongs to the Aspose.Pdf.Facades namespace, which may be deprecated in future releases; consider using the newer Aspose.Pdf.Security namespace if available.
- A valid PKCS#7 certificate file and correct password are required; otherwise signing will fail.
- Custom appearance may not be rendered identically across all PDF viewers.

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for facades-signatures patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-11-30 | Run: `20261130_220615_66d17c`
<!-- AUTOGENERATED:END -->
