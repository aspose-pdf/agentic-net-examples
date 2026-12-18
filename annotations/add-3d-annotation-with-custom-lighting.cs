// Add 3D Annotation with Custom Lighting to PDF Page
//
// Demonstrates loading a PDF, creating a PDF3DAnnotation with a custom lighting scheme and render
// mode, placing it on page 8, and saving the modified document.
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
        const string modelPath = "model.u3d"; // path to your 3D model (U3D or PRC)

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 8 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 8)
            {
                Console.Error.WriteLine("The document does not contain page 8.");
                return;
            }

            // Get page 8
            Page page = doc.Pages[8];

            // Define the rectangle where the 3D annotation will appear (coordinates in points)
            // Fully qualified to avoid ambiguity with System.Drawing.Rectangle
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 400, 800);

            // -----------------------------------------------------------------
            // 3D annotation creation – using the correct PDF3D* types
            // -----------------------------------------------------------------
            // 1. 3D content (U3D/PRC file). The file must exist; otherwise the
            //    annotation will be created without a model.
            PDF3DContent content;
            if (File.Exists(modelPath))
            {
                content = new PDF3DContent(modelPath);
            }
            else
            {
                // Empty placeholder – allows compilation when a model is not supplied.
                content = new PDF3DContent();
            }

            // 2. Lighting scheme – choose a preset (Simple, CAD, Headlamp, etc.)
            var lightingScheme = new PDF3DLightingScheme(LightingSchemeType.Headlamp);

            // 3. Render mode – choose how the model is rendered (Solid, Wireframe, etc.)
            var renderMode = new PDF3DRenderMode(RenderModeType.Solid);

            // 4. Artwork – combines content, lighting and render mode
            var artwork = new PDF3DArtwork(doc, content, lightingScheme, renderMode);

            // 5. Activation – when the 3D annotation becomes active (e.g., when the page is opened)
            PDF3DActivation activation = PDF3DActivation.activeWhenOpen;

            // 6. Create the annotation itself
            var pdf3DAnnotation = new PDF3DAnnotation(page, rect, artwork, activation);

            // Optionally set the default view index (0 = first view in the view array)
            pdf3DAnnotation.SetDefaultViewIndex(0);

            // Add the annotation to the page
            page.Annotations.Add(pdf3DAnnotation);

            // Save the modified PDF (still inside the using block)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with 3D annotation to '{outputPath}'.");
    }
}
