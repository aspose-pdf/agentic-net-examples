// Add Pink Squiggly Annotation to PDF Page 15
//
// Shows how to load a PDF, create a pink squiggly annotation with 60% opacity on page 15, and save
// the modified document.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "SquigglyStyled.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 15 pages
            if (doc.Pages.Count < 15)
            {
                Console.Error.WriteLine("The document has fewer than 15 pages.");
                return;
            }

            // Define the annotation rectangle (coordinates in points)
            // Here we place it at (100,500) lower‑left and (300,550) upper‑right
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Create a pink squiggly annotation with 60% opacity
            SquigglyAnnotation squiggly = new SquigglyAnnotation(doc.Pages[15], rect)
            {
                // Use Aspose.Pdf.Color to stay cross‑platform
                Color   = Aspose.Pdf.Color.FromRgb(1.0, 0.75, 0.8), // pink
                Opacity = 0.6
            };

            // Add the annotation to the page's annotation collection
            doc.Pages[15].Annotations.Add(squiggly);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Squiggly annotation added and saved to '{outputPath}'.");
    }
}