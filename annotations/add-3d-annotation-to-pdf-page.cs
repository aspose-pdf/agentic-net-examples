// Add 3D Model Annotation to PDF Page 21
//
// Demonstrates loading a PDF with Aspose.Pdf, creating a PDF3DArtwork with lighting and render
// settings, adding a PDF3DAnnotation with specific flags to page 21, and saving the result.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            if (doc.Pages.Count < 21)
            {
                Console.Error.WriteLine("The document has fewer than 21 pages.");
                return;
            }

            // Rectangle where the annotation will be placed (llx, lly, urx, ury)
            Rectangle rect = new Rectangle(100, 500, 300, 700);

            // 3D content – path to a .u3d/.prc file (empty string is acceptable for compilation only)
            PDF3DContent content = new PDF3DContent("");

            // Optional: choose a lighting scheme and render mode for the 3D artwork
            PDF3DLightingScheme lighting = new PDF3DLightingScheme(LightingSchemeType.CAD);
            PDF3DRenderMode render = new PDF3DRenderMode(RenderModeType.Solid);
            render.SetFaceColor(Color.Silver);
            render.SetOpacity(0.8);
            render.SetAuxiliaryColour(Color.Gray);

            // Create the artwork with document, content, lighting and render mode
            PDF3DArtwork artwork = new PDF3DArtwork(doc, content, lighting, render);

            // Create the 3D annotation – activation is an enum value (lower‑case members)
            PDF3DAnnotation pdf3d = new PDF3DAnnotation(
                doc.Pages[21],
                rect,
                artwork,
                PDF3DActivation.activeWhenOpen)
            {
                Name = "3DModel",
                // Use the generic AnnotationFlags enum for visibility/printing options
                Flags = AnnotationFlags.Print | AnnotationFlags.Hidden
            };

            // Add the annotation to page 21
            doc.Pages[21].Annotations.Add(pdf3d);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with 3D annotation to '{outputPath}'.");
    }
}
