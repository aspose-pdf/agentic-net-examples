---
name: privacy
description: C# examples for privacy using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - privacy

> **Privacy** in PDF using C# / .NET -- **39** verified, compile-tested examples for **Aspose.PDF for .NET** 26.11.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **privacy** category.
This folder contains standalone C# examples for privacy operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **privacy**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf;` (39/39 files) ← category-specific
- `using Aspose.Pdf.Security.HiddenDataSanitization;` (29/39 files) ← category-specific
- `using Aspose.Pdf.Devices;` (7/39 files)
- `using Aspose.Pdf.Optimization;` (6/39 files)
- `using Aspose.Pdf.Annotations;` (2/39 files)
- `using System;` (39/39 files)
- `using System.IO;` (39/39 files)
- `using System.Collections.Generic;` (2/39 files)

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
| [compress-sanitize-pdf-high-image-compression](./compress-sanitize-pdf-high-image-compression.cs) | Compress and Sanitize PDF with High Image Compression | `Document`, `OptimizationOptions`, `ImageCompressionOptions` | Demonstrates loading a PDF, applying high‑level image compression without rasterising pages, sani... |
| [flatten-forms-layers-sanitize-pdf](./flatten-forms-layers-sanitize-pdf.cs) | Flatten Forms and Layers and Sanitize PDF | `Document`, `Page`, `Layer` | Loads a PDF, flattens interactive form fields and optional content layers, removes embedded files... |
| [flatten-forms-layers-sanitize-pdf__v2](./flatten-forms-layers-sanitize-pdf__v2.cs) | Flatten Forms and Layers, Then Sanitize PDF | `Document`, `Page`, `Layer` | Loads a PDF, flattens interactive form fields and optional‑content groups (layers), removes embed... |
| [flatten-pdf-forms-hidden-data-sanitizer](./flatten-pdf-forms-hidden-data-sanitizer.cs) | Flatten PDF Form Fields Using Hidden Data Sanitizer | `Document`, `HiddenDataSanitizationOptions`, `HiddenDataSanitizer` | Loads a PDF, configures HiddenDataSanitizationOptions to flatten all form fields, sanitizes the d... |
| [low-compression-image-optimization-and-sanitizatio...](./low-compression-image-optimization-and-sanitization.cs) | Low Compression Image Optimization and PDF Sanitization | `Document`, `OptimizationOptions`, `OptimizeResources` | The example loads a PDF, applies low‑compression (high‑quality) image optimization using Optimiza... |
| [optimize-and-sanitize-pdf](./optimize-and-sanitize-pdf.cs) | Optimize and Sanitize PDF with Image Compression | `Document`, `All`, `OptimizationOptions` | Shows how to load a PDF, enable all optimization options, lower image quality for higher compress... |
| [rasterize-pdf-pages-and-sanitize](./rasterize-pdf-pages-and-sanitize.cs) | Rasterize PDF Pages to Images and Sanitize PDF | `Document`, `Page`, `JpegDevice` | Loads a PDF, converts each page to a 72‑DPI JPEG image, rebuilds a new PDF with those images, rem... |
| [rasterize-pdf-to-sanitized-pdf](./rasterize-pdf-to-sanitized-pdf.cs) | Rasterize PDF Pages and Save Sanitized PDF | `Document`, `Page`, `Resolution` | Loads a PDF, rasterizes each page to a JPEG image at 200 DPI, embeds the images into a new PDF, a... |
| [remove-annotations-flatten-forms-sanitize-pdf](./remove-annotations-flatten-forms-sanitize-pdf.cs) | Remove Annotations, Flatten Forms, and Sanitize PDF | `Document`, `Page`, `Flatten` | Loads a PDF, clears all annotations, flattens form fields into static content, sanitizes hidden d... |
| [remove-hidden-data-and-flatten-pdf-forms](./remove-hidden-data-and-flatten-pdf-forms.cs) | Remove Hidden Data and Flatten PDF Forms | `Document`, `HiddenDataSanitizationOptions`, `HiddenDataSanitizer` | Loads a PDF, sanitizes it by removing hidden data such as JavaScript, actions, and embedded files... |
| [remove-pdf-attachments-hidden-data-sanitizer](./remove-pdf-attachments-hidden-data-sanitizer.cs) | Remove PDF Attachments Using Hidden Data Sanitizer | `Document`, `HiddenDataSanitizationOptions`, `HiddenDataSanitizer` | Demonstrates loading a PDF, configuring HiddenDataSanitizationOptions to strip embedded attachmen... |
| [remove-pdf-metadata](./remove-pdf-metadata.cs) | Remove PDF Metadata Using Hidden Data Sanitizer | `Document`, `HiddenDataSanitizationOptions`, `HiddenDataSanitizer` | Demonstrates loading a PDF, configuring HiddenDataSanitizationOptions to strip metadata, sanitizi... |
| [sanitize-pdf-convert-pages-to-images](./sanitize-pdf-convert-pages-to-images.cs) | Sanitize PDF by Converting Pages to Images | `Document`, `HiddenDataSanitizationOptions`, `HiddenDataSanitizer` | Loads a PDF, sanitizes hidden data by converting each page to a 150 DPI image, and saves the clea... |
| [sanitize-pdf-convert-pages-to-images__v2](./sanitize-pdf-convert-pages-to-images__v2.cs) | Sanitize PDF by Converting Pages to Images | `Document`, `Page`, `Resolution` | Loads a PDF, renders each page to a PNG image at 150 DPI, and rebuilds a new PDF containing only ... |
| [sanitize-pdf-convert-pages-to-images__v3](./sanitize-pdf-convert-pages-to-images__v3.cs) | Sanitize PDF and Convert Pages to 200 DPI Images | `Document`, `JpegDevice`, `Page` | Loads a PDF, renders each page to a 200 DPI JPEG image (discarded), removes annotations, metadata... |
| [sanitize-pdf-convert-pages-to-images__v4](./sanitize-pdf-convert-pages-to-images__v4.cs) | Sanitize PDF by Converting Pages to Images (200 DPI) | `Document`, `Page`, `JpegDevice` | Loads a PDF, rasterizes each page to a 200 DPI JPEG image, inserts the images into a new PDF docu... |
| [sanitize-pdf-convert-pages-to-images__v5](./sanitize-pdf-convert-pages-to-images__v5.cs) | Sanitize PDF by Converting Pages to Images (96 DPI) | `Document`, `HiddenDataSanitizationOptions`, `HiddenDataSanitizer` | Loads a PDF, configures hidden‑data sanitization to convert each page to an image at 96 DPI, sani... |
| [sanitize-pdf-flatten-layers](./sanitize-pdf-flatten-layers.cs) | Sanitize PDF by Flattening Layers | `Document`, `HiddenDataSanitizationOptions`, `HiddenDataSanitizer` | Demonstrates loading a PDF with Aspose.Pdf, configuring HiddenDataSanitizationOptions to flatten ... |
| [sanitize-pdf-hidden-data-high-compression](./sanitize-pdf-hidden-data-high-compression.cs) | Sanitize PDF Hidden Data with High Image Compression | `Document`, `OptimizeResources`, `HiddenDataSanitizationOptions` | Loads a PDF, applies high image compression, removes hidden metadata and other concealed content ... |
| [sanitize-pdf-hidden-data-preserve-attachments](./sanitize-pdf-hidden-data-preserve-attachments.cs) | Sanitize PDF Hidden Data While Preserving Attachments | `Document`, `All`, `HiddenDataSanitizer` | Loads a PDF, configures hidden‑data sanitization to keep attachments, sanitizes the document, and... |
| [sanitize-pdf-hidden-data-preserve-layers](./sanitize-pdf-hidden-data-preserve-layers.cs) | Sanitize PDF Hidden Data While Preserving Layers | `Document`, `All`, `HiddenDataSanitizer` | Loads a PDF, creates a HiddenDataSanitizationOptions object with all features enabled, disables l... |
| [sanitize-pdf-hidden-data](./sanitize-pdf-hidden-data.cs) | Sanitize PDF to Remove Hidden Data | `Document`, `All`, `HiddenDataSanitizer` | Shows how to use Aspose.Pdf's HiddenDataSanitizer with all sanitization options to strip hidden i... |
| [sanitize-pdf-high-compression](./sanitize-pdf-high-compression.cs) | Sanitize PDF and Apply High Image Compression | `Document`, `OptimizeResources`, `HiddenDataSanitizationOptions` | Loads a PDF, aggressively compresses embedded images, removes search index and private informatio... |
| [sanitize-pdf-preserve-metadata](./sanitize-pdf-preserve-metadata.cs) | Sanitize PDF While Preserving Metadata | `Document`, `HiddenDataSanitizationOptions`, `HiddenDataSanitizer` | Loads a PDF, sanitizes hidden data using Aspose.Pdf's HiddenDataSanitizer with metadata removal d... |
| [sanitize-pdf-remove-annotations-metadata](./sanitize-pdf-remove-annotations-metadata.cs) | Sanitize PDF by Removing Annotations and Metadata | `Document`, `HiddenDataSanitizationOptions`, `HiddenDataSanitizer` | Loads a PDF, removes all annotations and metadata using hidden‑data sanitization, and saves the c... |
| [sanitize-pdf-remove-annotations](./sanitize-pdf-remove-annotations.cs) | Sanitize PDF by Removing Annotations | `Document`, `HiddenDataSanitizationOptions`, `HiddenDataSanitizer` | Loads a PDF, configures hidden‑data sanitization to strip all annotations, sanitizes the document... |
| [sanitize-pdf-remove-annotations__v2](./sanitize-pdf-remove-annotations__v2.cs) | Sanitize PDF by Removing Annotations | `Document`, `HiddenDataSanitizationOptions`, `HiddenDataSanitizer` | Loads a PDF, uses Aspose.Pdf's HiddenDataSanitizer to strip hidden data like annotations, and sav... |
| [sanitize-pdf-remove-annotations__v3](./sanitize-pdf-remove-annotations__v3.cs) | Sanitize PDF by Removing Annotations | `Document`, `Page`, `Annotations` | Loads a PDF, clears all annotations on each page to sanitize the document, and saves the cleaned ... |
| [sanitize-pdf-remove-annotations__v4](./sanitize-pdf-remove-annotations__v4.cs) | Sanitize PDF by Removing All Annotations | `Document`, `Page`, `Save` | Loads a PDF file, clears all page annotations to sanitize the document, and saves the cleaned PDF. |
| [sanitize-pdf-remove-attachments-convert-to-images](./sanitize-pdf-remove-attachments-convert-to-images.cs) | Sanitize PDF by Removing Attachments and Converting Pages to... | `Document`, `HiddenDataSanitizationOptions`, `HiddenDataSanitizer` | Loads a PDF, removes any embedded attachments, converts each page to a 300 DPI image, and saves t... |
| ... | | | *and 9 more files* |

## Category Statistics
- Total examples: 39

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for privacy patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-07 | Run: `20261207_003833_e7d0cf`
<!-- AUTOGENERATED:END -->
