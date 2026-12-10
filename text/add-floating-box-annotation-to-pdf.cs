// Add Floating Box Annotation to PDF
//
// Demonstrates loading a PDF, creating a SquareAnnotation that acts as a floating box with custom
// size, color, and border, adding it to a page, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Choose the page where the floating box will be placed (first page in this example)
            Page page = doc.Pages[1];

            // Define the rectangle for the floating box (llx, lly, urx, ury)
            // Here we place it at (100,500) with a width of 200 and height of 100 points
            var rect = new Aspose.Pdf.Rectangle(100, 500, 100 + 200, 500 + 100);

            // Create a SquareAnnotation that will act as a floating box
            SquareAnnotation floatingBox = new SquareAnnotation(page, rect);
            // Set the interior (background) colour of the box
            floatingBox.Color = Aspose.Pdf.Color.LightGray;
            // Set a thin border around the box (Border must be assigned after the instance exists)
            floatingBox.Border = new Border(floatingBox) { Width = 1 };

            // Add the annotation to the page
            page.Annotations.Add(floatingBox);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"FloatingBox (implemented as SquareAnnotation) added and PDF saved to '{outputPath}'.");
    }
}
