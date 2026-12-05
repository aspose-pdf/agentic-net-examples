---
name: optimization
description: C# examples for optimization using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - optimization

> **Optimization** in PDF using C# / .NET -- **20** verified, compile-tested examples for **Aspose.PDF for .NET** 26.11.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **optimization** category.
This folder contains standalone C# examples for optimization operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **optimization**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf;` (20/20 files) ← category-specific
- `using Aspose.Pdf.Optimization;` (15/20 files) ← category-specific
- `using System;` (20/20 files)
- `using System.IO;` (20/20 files)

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
| [compress-pdf-images-flate-encoding](./compress-pdf-images-flate-encoding.cs) | Compress PDF Images with Flate Encoding | `Document`, `OptimizationOptions`, `ImageCompressionOptions` | Demonstrates loading a PDF, configuring ImageCompressionOptions to use Flate encoding, optimizing... |
| [compress-pdf-images-flate](./compress-pdf-images-flate.cs) | Compress PDF Images with Flate (ZIP) Compression | `Document`, `OptimizationOptions`, `ImageCompressionOptions` | Loads a PDF, configures OptimizationOptions to compress all images using Flate (ZIP) compression,... |
| [compress-pdf-images-quality-50](./compress-pdf-images-quality-50.cs) | Compress PDF Images to Quality 50 | `Document`, `OptimizationOptions`, `ImageCompressionOptions` | Demonstrates loading a PDF, configuring image compression to 50% quality using Aspose.Pdf's Optim... |
| [compress-pdf-images-quality](./compress-pdf-images-quality.cs) | Compress PDF Images with Specified Quality | `Document`, `OptimizationOptions`, `ImageCompressionOptions` | Demonstrates how to open a PDF, enable image compression, set the image quality to 50%, optimize ... |
| [link-duplicate-streams-optimization](./link-duplicate-streams-optimization.cs) | Link Duplicate Streams During PDF Optimization | `Document`, `OptimizationOptions`, `LinkDuplicateStreams` | Demonstrates how to enable linking of duplicate streams in a PDF by setting OptimizationOptions.L... |
| [load-pdf-configure-imagecompressionoptions.compres...](./load-pdf-configure-imagecompressionoptions.compressimages-true-imagequality-50-optimize-and-save-compressedimages.pdf.cs) | Load Pdf Configure Imagecompressionoptions.Compressimages Tr... |  | Load Pdf Configure Imagecompressionoptions.Compressimages True Imagequality 50 Optimize And Save ... |
| [optimize-pdf-for-web-delivery](./optimize-pdf-for-web-delivery.cs) | Optimize PDF for Web Delivery (Linearization) | `Document`, `Optimize`, `Save` | Loads a PDF, applies Aspose.Pdf's Optimize method to linearize the document for faster web viewin... |
| [optimize-pdf-for-web](./optimize-pdf-for-web.cs) | Optimize PDF for Web (Fast Web View) | `Document`, `Optimize`, `Save` | Demonstrates opening a PDF with Aspose.Pdf, applying the Optimize() method to enable Fast Web Vie... |
| [optimize-pdf-link-duplicate-streams](./optimize-pdf-link-duplicate-streams.cs) | Optimize PDF by Linking Duplicate Streams | `Document`, `OptimizationOptions`, `OptimizeResources` | Demonstrates loading a PDF, enabling the LinkDuplicateStreams option, optimizing resources, and s... |
| [optimize-pdf-resources-remove-unused-objects](./optimize-pdf-resources-remove-unused-objects.cs) | Optimize PDF Resources (Remove Unused Objects & Link Duplica... | `Document`, `OptimizationOptions`, `OptimizeResources` | Demonstrates loading a PDF, configuring OptimizationOptions to delete unused objects and merge id... |
| [optimize-pdf-resources](./optimize-pdf-resources.cs) | Optimize PDF Resources to Reduce File Size | `Document`, `OptimizeResources`, `Save` | Loads a PDF document, calls OptimizeResources to shrink images, fonts and other resources, and sa... |
| [reduce-pdf-file-size](./reduce-pdf-file-size.cs) | Reduce PDF File Size by Optimizing Resources | `Document`, `OptimizeResources`, `Save` | Loads a PDF document, calls OptimizeResources to compress images, fonts and other resources, and ... |
| [remove-unused-objects-from-pdf](./remove-unused-objects-from-pdf.cs) | Remove Unused Objects from PDF | `Document`, `OptimizationOptions`, `OptimizeResources` | Demonstrates how to load a PDF, configure OptimizationOptions to remove unused objects, apply the... |
| [remove-unused-objects-from-pdf__v2](./remove-unused-objects-from-pdf__v2.cs) | Remove Unused Objects from PDF | `Document`, `OptimizationOptions`, `OptimizeResources` | Demonstrates how to load a PDF, configure OptimizationOptions to remove unused objects, apply the... |
| [remove-unused-streams-from-pdf](./remove-unused-streams-from-pdf.cs) | Remove Unused Streams from PDF | `Document`, `OptimizationOptions`, `OptimizeResources` | Demonstrates enabling RemoveUnusedStreams in OptimizationOptions, applying OptimizeResources on a... |
| [remove-unused-streams-from-pdf__v2](./remove-unused-streams-from-pdf__v2.cs) | Remove Unused Streams from PDF | `Document`, `OptimizationOptions`, `OptimizeResources` | Loads a PDF, configures OptimizationOptions to remove unused streams, applies OptimizeResources, ... |
| [resize-pdf-images-optimization](./resize-pdf-images-optimization.cs) | Resize PDF Images Using Optimization Options | `Document`, `OptimizationOptions`, `ImageCompressionOptions` | Demonstrates how to open a PDF, enable image resizing with a maximum resolution of 300 DPI, optim... |
| [resize-pdf-images-to-300-dpi](./resize-pdf-images-to-300-dpi.cs) | Resize PDF Images to 300 DPI Using OptimizeResources | `Document`, `OptimizeResources`, `Save` | Shows how to open a PDF, down‑sample its images to roughly 300 DPI with Document.OptimizeResource... |
| [reuse-page-content-optimization](./reuse-page-content-optimization.cs) | Reuse Page Content Streams in PDF Optimization | `Document`, `OptimizationOptions`, `AllowReusePageContent` | Demonstrates how to open a PDF, enable reuse of page content streams via OptimizationOptions, run... |
| [reuse-page-content-optimization__v2](./reuse-page-content-optimization__v2.cs) | Reuse Page Content Streams with PDF Optimization | `Document`, `OptimizationOptions`, `OptimizeResources` | Demonstrates how to enable reuse of page content streams in a PDF by setting OptimizationOptions.... |

## Category Statistics
- Total examples: 20

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for optimization patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-05 | Run: `20261205_124447_075e9a`
<!-- AUTOGENERATED:END -->
