---
name: operators
description: C# examples for operators using Aspose.PDF for .NET
language: csharp
framework: net10.0
parent: ../agents.md
---

# AGENTS - operators

> **Operators** in PDF using C# / .NET -- **24** verified, compile-tested examples for **Aspose.PDF for .NET** 26.11.0. Each `.cs` file is a standalone, build-validated console example, generated and runtime-checked by an AI agent before publishing.

## Persona

You are a C# developer specializing in PDF processing using Aspose.PDF for .NET,
working within the **operators** category.
This folder contains standalone C# examples for operators operations.
See the root [agents.md](../agents.md) for repository-wide conventions and boundaries.

## Scope
- This folder contains examples for **operators**.
- Files are standalone `.cs` examples stored directly in this folder.

## Required Namespaces

- `using Aspose.Pdf;` (24/24 files) ← category-specific
- `using Aspose.Pdf.Operators;` (22/24 files) ← category-specific
- `using Aspose.Pdf.Text;` (3/24 files)
- `using System;` (24/24 files)
- `using System.IO;` (20/24 files)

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
| [add-image-to-pdf-with-transformation-matrix](./add-image-to-pdf-with-transformation-matrix.cs) | Add Image to PDF with Transformation Matrix | `Document`, `Page`, `Add` | Demonstrates loading an external image into a PDF, positioning and scaling it using a Concatenate... |
| [add-xform-to-pdf-page-with-gsave-grestore](./add-xform-to-pdf-page-with-gsave-grestore.cs) | Add XForm to PDF Page and Wrap with GSave/GRestore | `Document`, `Page`, `XForm` | The example loads an existing PDF, creates a form XObject (XForm) containing a blue rectangle, re... |
| [create-draw-xform-with-matrix](./create-draw-xform-with-matrix.cs) | Create and Draw an XForm with a Transformation Matrix | `Document`, `Page`, `FindFont` | Demonstrates how to create a form XObject (XForm), add low‑level text operators to it, register i... |
| [create-use-xform-pdf](./create-use-xform-pdf.cs) | Create and Use XForm (Form XObject) in PDF | `Document`, `Page`, `XForm` | Shows how to create a form XObject, add drawing operators wrapped with GSave/GRestore, register i... |
| [create-xform-and-place-on-pdf-page](./create-xform-and-place-on-pdf-page.cs) | Create XForm and Place on PDF Page | `Document`, `Page`, `CreateNewForm` | Demonstrates how to create a Form XObject (XForm) with Aspose.Pdf, define its drawing using PDF o... |
| [create-xform-draw-do-operator](./create-xform-draw-do-operator.cs) | Create XForm and Render with Do Operator | `Document`, `Page`, `XForm` | Demonstrates how to create a Form XObject (XForm), draw graphics into it using low‑level PDF oper... |
| [create-xform-with-transformation-pdf](./create-xform-with-transformation-pdf.cs) | Create and Place XForm with Transformation in PDF | `Document`, `Page`, `XForm` | Demonstrates how to create a form XObject (XForm), add drawing operators to its content, register... |
| [embed-image-using-low-level-pdf-operators](./embed-image-using-low-level-pdf-operators.cs) | Embed Image Using Low-Level PDF Operators | `Document`, `Page`, `Add` | Demonstrates adding an image to a PDF page by inserting it into the page resources and drawing it... |
| [insert-custom-pdf-operators](./insert-custom-pdf-operators.cs) | Insert Custom PDF Operators into a Page | `Document`, `Page`, `OperatorCollection` | Demonstrates how to access a page's content stream, insert low‑level PDF graphics operators (q, r... |
| [insert-gsave-grestore-operators](./insert-gsave-grestore-operators.cs) | Insert GSave and GRestore Operators on PDF Pages | `Document`, `Page`, `Contents` | Demonstrates wrapping each page's content stream with GSave and GRestore operators using Aspose.P... |
| [insert-image-with-gsave-grestore](./insert-image-with-gsave-grestore.cs) | Insert Image Using GSave and GRestore Operators | `Document`, `Page`, `GSave` | Demonstrates how to wrap page content with GSave/GRestore operators, add an image to the page res... |
| [insert-image-with-gsave-grestore__v2](./insert-image-with-gsave-grestore__v2.cs) | Insert Image with GSave and GRestore Operators | `Document`, `Page`, `Add` | Shows how to add an image to a PDF page, encapsulating the drawing commands between GSave and GRe... |
| [insert-rotated-image-into-pdf](./insert-rotated-image-into-pdf.cs) | Insert Rotated Image into PDF using Graphics Operators | `Document`, `Page`, `Add` | Demonstrates adding an image to an existing PDF page, rotating it with a transformation matrix, a... |
| [insert-rotated-image-into-pdf__v2](./insert-rotated-image-into-pdf__v2.cs) | Insert Rotated Image into PDF using GSave and ConcatenateMat... | `Document`, `Page`, `Add` | Demonstrates how to save the graphics state, apply a rotation matrix, draw an image with the Do o... |
| [place-image-with-concatenatematrix-do](./place-image-with-concatenatematrix-do.cs) | Place Image on PDF Page Using ConcatenateMatrix and Do Opera... | `Document`, `Page`, `Add` | Demonstrates how to add an image to a PDF page, translate its position with the ConcatenateMatrix... |
| [position-image-with-concatenatematrix-do](./position-image-with-concatenatematrix-do.cs) | Position Image with ConcatenateMatrix and Do Operators | `Document`, `Page`, `XImage` | Demonstrates how to place an image at a specific location in a PDF by inserting a ConcatenateMatr... |
| [remove-closepathstroke-fill-operators](./remove-closepathstroke-fill-operators.cs) | Remove ClosePathStroke and Fill Operators from PDF Pages | `Document`, `Page`, `OperatorCollection` | Shows how to load a PDF, iterate through each page's content stream, delete the ClosePathStroke a... |
| [remove-closepathstroke-operators](./remove-closepathstroke-operators.cs) | Remove ClosePathStroke Operators from PDF Pages | `Document`, `Page`, `OperatorCollection` | Shows how to load a PDF, iterate through each page's operator collection, delete all ClosePathStr... |
| [remove-fill-operators-from-pdf](./remove-fill-operators-from-pdf.cs) | Remove Fill Operators from PDF Content Streams | `Document`, `Page`, `OperatorCollection` | Shows how to load a PDF, iterate through each page's content stream, delete fill‑related operator... |
| [remove-fill-stroke-operators](./remove-fill-stroke-operators.cs) | Remove Fill and Stroke Operators from PDF Pages | `Document`, `Page`, `OperatorCollection` | Demonstrates how to open a PDF, iterate through each page's content operators, delete any Fill or... |
| [remove-stroke-closepathstroke-fill-operators](./remove-stroke-closepathstroke-fill-operators.cs) | Remove Stroke, ClosePathStroke, and Fill Operators from PDF ... | `Document`, `Page`, `OperatorCollection` | Shows how to load a PDF, iterate over a page's content operators, delete Stroke, ClosePathStroke,... |
| [remove-stroke-operators-from-pdf](./remove-stroke-operators-from-pdf.cs) | Remove Stroke Operators from PDF Pages | `Document`, `Page`, `OperatorCollection` | Shows how to access each page's operator collection, delete all Stroke operators, and save the re... |
| [scale-pdf-pages-with-gsave-concatenatematrix](./scale-pdf-pages-with-gsave-concatenatematrix.cs) | Scale PDF Pages with GSave, ConcatenateMatrix, and GRestore | `Document`, `Page`, `GSave` | Loads a PDF, wraps each page's content stream with GSave and GRestore operators, inserts a Concat... |
| [wrap-page-content-gsave-grestore-remove-stroke](./wrap-page-content-gsave-grestore-remove-stroke.cs) | Wrap Page Content with GSave/GRestore and Remove Stroke Oper... | `Document`, `Page`, `OperatorCollection` | Shows how to insert GSave and GRestore operators around each page's content stream and delete all... |

## Category Statistics
- Total examples: 24

## Category-Specific Tips

### Key API Surface
- `Aspose.Pdf.Document`
- `Aspose.Pdf.Matrix`
- `Aspose.Pdf.OperatorCollection`
- `Aspose.Pdf.Operators.BDC`
- `Aspose.Pdf.Operators.BDC.Accept`
- `Aspose.Pdf.Operators.BDC.Properties`
- `Aspose.Pdf.Operators.BDC.Tag`
- `Aspose.Pdf.Operators.BDC.ToString`
- `Aspose.Pdf.Operators.ClosePathStroke`
- `Aspose.Pdf.Operators.ConcatenateMatrix`
- `Aspose.Pdf.Operators.Do`
- `Aspose.Pdf.Operators.Fill`
- `Aspose.Pdf.Operators.GRestore`
- `Aspose.Pdf.Operators.GSave`
- `Aspose.Pdf.Operators.MoveTextPosition`

### Rules
- To place an image on {page}, first add the image stream ({image_stream}) to {page}.Resources.Images, then append the operators in order: GSave, ConcatenateMatrix (with a matrix derived from the desired {rect}), Do (using the image name retrieved from the resources), and finally GRestore.
- Create a placement matrix from a {rect} using: new Matrix(new double[] { rect.URX - rect.LLX, 0, 0, rect.URY - rect.LLY, rect.LLX, rect.LLY }). This matrix maps the image to the rectangle's coordinates.
- After modifying the page contents, persist the changes by calling {doc}.Save({output_pdf}).
- Create an XForm on {page} of {doc} using XForm.CreateNewForm({page}, {doc}), add it to {page}.Resources.Forms, then within the XForm's Contents add a GSave, a ConcatenateMatrix({float_width},0,0,{float_height},0,0) to set size, load an image stream from {string_literal} and add it to form.Resources.Images, retrieve the XImage via form.Resources.Images[form.Resources.Images.Count], draw the image with a Do operator using the XImage.Name, and finish with a GRestore.
- To draw an existing XForm {form} at a specific location on a page, insert a GSave, apply a translation matrix with ConcatenateMatrix(1,0,0,1,{float_x},{float_y}), invoke a Do operator with {form}.Name, and close with a GRestore.

### Warnings
- The example accesses the newly added image via page.Resources.Images[page.Resources.Images.Count]; this relies on 1‑based indexing of the Images collection and may be error‑prone if the collection indexing changes.
- The FileStream used for the image is not explicitly disposed; in production code it should be wrapped in a using statement.
- The exact type name for the resources collection (e.g., Aspose.Pdf.Resources) is inferred; verify against the library version.
- OperatorCollection is used via doc.Pages[1].Contents; the fully qualified name may differ.
- The actual Delete call is commented out in the sample, so the example does not produce an output PDF with removed graphics.

## General Tips
- See parent [AGENTS.md](../AGENTS.md) for:
  - **Boundaries** -- Always / Ask First / Never rules for all examples
  - **Common Mistakes** -- verified anti-patterns that cause build failures
  - **Domain Knowledge** -- cross-cutting API-specific gotchas
  - **Testing Guide** -- build and run verification steps
- Review code examples in this folder for operators patterns

<!-- AUTOGENERATED:START -->
Updated: 2026-12-05 | Run: `20261205_113447_2ca10b`
<!-- AUTOGENERATED:END -->
