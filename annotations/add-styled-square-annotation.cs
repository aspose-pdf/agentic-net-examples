// Add Styled Square Annotation to PDF
//
// Demonstrates loading a PDF, creating a yellow-filled square annotation with a 1‑point black
// border, and saving the result as a new PDF file.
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
        const string outputPath = "SquareStyled.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Get the first page where the annotation will be placed
            Page page = doc.Pages[1];

            // Define the rectangle for the annotation (llx, lly, urx, ury)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 100, 200, 200);

            // Create the square annotation using the page and rectangle
            SquareAnnotation square = new SquareAnnotation(page, rect)
            {
                // Yellow fill color
                InteriorColor = Aspose.Pdf.Color.Yellow,
                // Optional outline colour (default is black)
                Color = Aspose.Pdf.Color.Black
            };

            // Set border width to 1 point (use Border constructor that takes the parent annotation)
            square.Border = new Border(square) { Width = 1 };

            // Add the annotation to the page
            page.Annotations.Add(square);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved styled PDF to '{outputPath}'.");
    }
}
