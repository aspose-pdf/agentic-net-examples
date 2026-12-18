// Add Thick Teal Line Annotation to PDF Page 16
//
// Demonstrates loading a PDF, creating a teal line annotation with a width of 5 points on page 16,
// and saving the modified document.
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
        const string outputPath = "ThickTealLine.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 16 exists (pages are 1‑based)
            if (doc.Pages.Count < 16)
            {
                Console.Error.WriteLine("The document does not contain page 16.");
                return;
            }

            // Page 16 reference
            Page page = doc.Pages[16];

            // Define the rectangle that bounds the line (horizontal line)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 400, 500);

            // Create a line annotation with explicit start and end points
            LineAnnotation line = new LineAnnotation(
                page,
                rect,
                new Aspose.Pdf.Point(100, 500),   // start point
                new Aspose.Pdf.Point(400, 500)    // end point
            );

            // Set the line colour (teal) and thickness (5 points)
            line.Color = Aspose.Pdf.Color.FromRgb(0, 0.502, 0.502);
            line.Border = new Border(line) { Width = 5 };

            // Add the annotation to the page's annotation collection
            page.Annotations.Add(line);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Annotated PDF saved to '{outputPath}'.");
    }
}
