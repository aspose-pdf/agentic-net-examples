// Add 3D Annotation Placeholder to PDF Page
//
// Loads a PDF, verifies that page 7 exists, and adds a square annotation as a placeholder for a 3‑D
// model with custom border and fill colors, then saves the document.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string u3dModelPath = "model.u3d";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(u3dModelPath))
        {
            // The U3D file is required for a real 3‑D annotation, but Aspose.PDF does not support
            // Pdf3DAnnotation. We continue and add a placeholder annotation instead.
            Console.Error.WriteLine($"U3D model not found (will add placeholder): {u3dModelPath}");
        }

        try
        {
            // Load the PDF document.
            using (Document doc = new Document(inputPdfPath))
            {
                // Ensure the document has at least 7 pages (1‑based indexing).
                if (doc.Pages.Count < 7)
                {
                    Console.Error.WriteLine("The PDF does not contain page 7.");
                    return;
                }

                Page page = doc.Pages[7];

                // Define the rectangle where the 3‑D annotation would appear.
                Rectangle rect = new Rectangle(100, 500, 400, 800);

                // Aspose.PDF for .NET does NOT provide Pdf3DAnnotation, Pdf3DView, or U3DFile types.
                // As a workaround we add a SquareAnnotation that visually marks the intended area.
                SquareAnnotation placeholder = new SquareAnnotation(page, rect)
                {
                    Color = Color.LightGray,                     // Border colour
                    InteriorColor = Color.FromRgb(0.9, 0.9, 0.9), // Fill colour
                    Contents = "3D model placeholder"
                };
                // Border must be created with the owning annotation as the constructor argument.
                placeholder.Border = new Border(placeholder) { Width = 2 };

                page.Annotations.Add(placeholder);

                // Save the modified PDF.
                doc.Save(outputPdfPath);
            }

            Console.WriteLine($"PDF saved with placeholder annotation: {outputPdfPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
