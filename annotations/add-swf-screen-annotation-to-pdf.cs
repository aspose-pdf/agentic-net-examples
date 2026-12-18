// Add Screen Annotation with SWF to PDF Page
//
// Demonstrates loading a PDF, creating a ScreenAnnotation that references a local SWF file, placing
// it on the first page, and saving the updated document.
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
        const string swfFilePath = "animation.swf";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(swfFilePath))
        {
            Console.Error.WriteLine($"SWF file not found: {swfFilePath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the document has at least one page.
            if (doc.Pages.Count < 1)
            {
                Console.Error.WriteLine("The PDF does not contain any pages.");
                return;
            }

            // Get the first page (1‑based indexing).
            Page page = doc.Pages[1];

            // Define the rectangle where the annotation will appear.
            // Fully qualified to avoid ambiguity with System.Drawing.Rectangle.
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 600);

            // Create the ScreenAnnotation and associate the SWF file.
            // The constructor requires the media file path.
            ScreenAnnotation screen = new ScreenAnnotation(page, rect, swfFilePath);

            // Add the annotation to the page.
            page.Annotations.Add(screen);

            // Save the modified PDF.
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"Screen annotation added and saved to '{outputPdfPath}'.");
    }
}
