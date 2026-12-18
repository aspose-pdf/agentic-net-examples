// Add Red Caret Annotation to PDF Page
//
// Demonstrates loading a PDF, creating a red caret annotation titled "Note" on the first page, and
// saving the updated document.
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

        // Load the PDF with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 1 exists
            if (doc.Pages.Count < 1)
            {
                Console.Error.WriteLine("Document contains no pages.");
                return;
            }

            Page page = doc.Pages[1];

            // Define the annotation rectangle (lower‑left x/y, upper‑right x/y)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 200, 550);

            // Create a CaretAnnotation, set its title and color (red)
            CaretAnnotation caret = new CaretAnnotation(page, rect)
            {
                Title = "Note",
                Color = Aspose.Pdf.Color.Red
            };

            // Add the annotation to the page
            page.Annotations.Add(caret);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Caret annotation added and saved to '{outputPath}'.");
    }
}