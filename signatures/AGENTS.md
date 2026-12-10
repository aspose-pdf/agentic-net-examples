---
name: signatures
description: C# examples for signatures using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - signatures

> **Signatures** in PDF using C# / .NET -- **15** verified, compile-tested examples for **Aspose.PDF for .NET** 26.11.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **signatures** category.
This folder contains standalone C# examples for signatures operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **signatures**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf;` (15/15 files) ← category-specific
- `using Aspose.Pdf.Forms;` (14/15 files) ← category-specific
- `using Aspose.Pdf.Signatures;` (3/15 files)
- `using System;` (15/15 files)
- `using System.IO;` (15/15 files)
- `using System.Security.Cryptography.X509Certificates;` (4/15 files)
- `using System.Linq;` (3/15 files)
- `using System.Text.Json;` (2/15 files)
- `using System.Drawing.Imaging;` (1/15 files)
- `using System.Security.Cryptography;` (1/15 files)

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
| [create-pkcs7-digital-signature-on-pdf](./create-pkcs7-digital-signature-on-pdf.cs) | Create PKCS#7 Digital Signature on PDF Page Using Aspose.Pdf | `Document`, `SignatureField`, `PKCS7` | Demonstrates loading a PDF, adding a signature field on the second page, signing it with a PKCS#7... |
| [create-pkcs7-digital-signature-pdf](./create-pkcs7-digital-signature-pdf.cs) | Create PKCS#7 Digital Signature on a PDF | `Document`, `Rectangle`, `SignatureField` | Demonstrates loading a PDF, adding a visible signature field on the first page, applying a PKCS#7... |
| [create-pkcs7-signatures-multiple-pages](./create-pkcs7-signatures-multiple-pages.cs) | Create PKCS7 Signatures on Multiple PDF Pages | `Document`, `SignatureField`, `PKCS7` | Loads a PDF, adds a PKCS7 signature field to pages 1‑3, signs each field, and saves the signed do... |
| [create-visible-pkcs7-detached-signature](./create-visible-pkcs7-detached-signature.cs) | Create Visible PKCS#7 Detached Signature on PDF Page | `Document`, `Rectangle`, `SignatureField` | Demonstrates loading a PDF, adding a visible signature field on the first page, applying a PKCS#7... |
| [detect-pdf-signature-compromise](./detect-pdf-signature-compromise.cs) | Detect Potential Signature Compromise in PDF | `Document`, `Form`, `Fields` | Loads a PDF, inspects its signature fields for unsigned signatures, and writes a JSON report indi... |
| [ecdsa-sha256-pdf-signature](./ecdsa-sha256-pdf-signature.cs) | Sign PDF with ECDSA (SHA‑256) using Aspose.Pdf | `Document`, `SignatureField`, `Rectangle` | Creates a self‑signed ECDSA certificate, adds a signature field to page 1 of a PDF, signs it with... |
| [ecdsa-signature-on-pdf-page-5](./ecdsa-signature-on-pdf-page-5.cs) | ECDSA Signature on PDF Page 5 | `Document`, `SignatureField`, `PKCS7` | Demonstrates loading a PDF, creating an ECDSA PKCS#7 signature, placing a visible signature field... |
| [extract-certificate-from-pdf-signature__v2](./extract-certificate-from-pdf-signature__v2.cs) | Extract Certificate from PDF Signature Field | `Document`, `Field`, `SignatureField` | Loads a PDF, locates the first signature form field, extracts the embedded X.509 certificate, and... |
| [extract-signature-images-from-pdf__v2](./extract-signature-images-from-pdf__v2.cs) | Extract Signature Images from PDF Form Fields | `Document`, `SignatureField`, `Form` | Loads a PDF, finds signature form fields, extracts their visual appearance as images, and saves e... |
| [extract-unsigned-content-coverage](./extract-unsigned-content-coverage.cs) | Extract Unsigned Content Coverage from PDF | `Document`, `Accept`, `UnsignedContentAbsorber` | Loads a PDF document, uses (or falls back from) the UnsignedContentAbsorber to obtain the unsigne... |
| [extract-unsigned-content-from-pdf](./extract-unsigned-content-from-pdf.cs) | Extract Unsigned Content Information from PDF | `Document`, `Pages`, `Form` | Loads a PDF, collects all page numbers and form field names as a proxy for unsigned content, and ... |
| [list-pdf-signature-names](./list-pdf-signature-names.cs) | List PDF Signature Field Names | `Document`, `Form`, `FieldCollection` | Loads a PDF document, extracts the names of all signature fields using Aspose.Pdf, and writes the... |
| [pkcs7-detached-signature-specific-pages](./pkcs7-detached-signature-specific-pages.cs) | Create PKCS#7 Detached Signature on Specific PDF Pages | `Document`, `SignatureField`, `PKCS7Detached` | Demonstrates loading a PDF, adding invisible signature fields on pages 2 and 4, applying a PKCS#7... |
| [sign-pdf-page-3-pkcs1-sha1](./sign-pdf-page-3-pkcs1-sha1.cs) | Sign PDF Page 3 with PKCS#1 SHA-1 | `Document`, `Rectangle`, `SignatureField` | Loads a PDF, adds a visible signature field on page 3, creates a PKCS#1 signature using a PFX cer... |
| [sign-pdf-with-base64-certificate](./sign-pdf-with-base64-certificate.cs) | Sign PDF with PKCS#7 Using Base64‑Encoded Certificate | `Document`, `SignatureField`, `ExternalSignature` | Demonstrates loading a PDF, creating a digital signature field on page 1, and signing it with a P... |

## Category Statistics
- Total examples: 15

## Category-Specific Tips

### Key API Surface
- `Aspose.Pdf.CryptoAlgorithm`
- `Aspose.Pdf.Document`
- `Aspose.Pdf.Document.ChangePasswords`
- `Aspose.Pdf.Document.Save`
- `Aspose.Pdf.Facades.PdfFileSignature`
- `Aspose.Pdf.Facades.PdfFileSignature.BindPdf`
- `Aspose.Pdf.Facades.PdfFileSignature.Save`
- `Aspose.Pdf.Facades.PdfFileSignature.Sign`
- `Aspose.Pdf.Forms.ExternalSignature`
- `Aspose.Pdf.Forms.Field`
- `Aspose.Pdf.Forms.PKCS7`
- `Aspose.Pdf.Forms.PKCS7.ContactInfo`
- `Aspose.Pdf.Forms.PKCS7.CustomAppearance`
- `Aspose.Pdf.Forms.PKCS7.Date`
- `Aspose.Pdf.Forms.PKCS7.Location`

### Rules
- Load a PDF that is encrypted with an owner password using the Document(string path, string ownerPassword) constructor.
- Invoke Document.ChangePasswords(oldOwnerPassword, newUserPassword, newOwnerPassword) to replace the existing passwords.
- Save the modified document with Document.Save(outputPath) after changing passwords.
- Instantiate Aspose.Pdf.Document with {input_pdf} and the owner password ({string_literal}) to load an encrypted PDF.
- Call Document.Decrypt() on the loaded document to remove all encryption.

### Warnings
- The example relies on the Document constructor overload that accepts a file path and an owner password; ensure this overload is available in the target Aspose.PDF version.
- ChangePasswords requires the original owner password; if only a user password is known, a different overload must be used.
- The permissions integer (0 in the example) represents the allowed operations; adjust according to required restrictions.
- CryptoAlgorithm enum values must be compatible with the PDF version; using RC4x128 may be deprecated in newer PDF standards.
- ExtractCertificate returns null when the signature does not contain a certificate; callers must check for null.

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for signatures patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-07 | Run: `20261207_035805_4018f8`
<!-- AUTOGENERATED:END -->
