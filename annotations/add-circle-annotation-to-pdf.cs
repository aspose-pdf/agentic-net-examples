// Add Circle Annotation to PDF
//
// Demonstrates loading a PDF, creating a red circle annotation with 60% opacity at a specified
// position, and saving the modified document.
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
        const string inputPath  = "input.pdf";          // source PDF
        const string outputPath = "CircleCreated.pdf";  // result PDF

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure there is at least one page
            if (doc.Pages.Count == 0)
            {
                Console.Error.WriteLine("The document contains no pages.");
                return;
            }

            // Use the first page (index 1, Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[1];

            // Define the bounding rectangle of the circle (center 250,250 radius 50)
            // Lower‑left (200,200), upper‑right (300,300)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(200, 200, 300, 300);

            // Create the circle annotation
            CircleAnnotation circle = new CircleAnnotation(page, rect)
            {
                // Set the border color to red (cross‑platform Aspose.Pdf.Color)
                Color   = Aspose.Pdf.Color.Red,
                // Set fill opacity (0 = fully transparent, 1 = fully opaque)
                Opacity = 0.6
            };

            // Add the annotation to the page's annotation collection
            page.Annotations.Add(circle);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Circle annotation added and saved to '{outputPath}'.");
    }
}