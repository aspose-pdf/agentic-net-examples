// Add Rectangle Annotation to PDF Page 3
//
// Demonstrates loading a PDF, creating a square (rectangle) figure annotation on page 3, and saving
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least three pages (pages are 1‑based)
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document does not contain a page 3.");
                return;
            }

            // Rectangle that defines the figure (a rectangle is represented by SquareAnnotation)
            Rectangle rect = new Rectangle(100, 500, 300, 700);

            // Create a square (rectangle) annotation on page 3
            SquareAnnotation square = new SquareAnnotation(doc.Pages[3], rect)
            {
                Color = Color.Blue,                     // stroke colour
                InteriorColor = Color.FromRgb(0.9, 0.9, 1.0), // fill colour (optional)
                Contents = "Sample rectangle figure"   // optional tooltip / alt text
            };
            // Set border width (line thickness)
            square.Border = new Border(square) { Width = 2 };

            // Add the annotation to the page
            doc.Pages[3].Annotations.Add(square);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Figure annotation added and saved to '{outputPath}'.");
    }
}
