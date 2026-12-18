// Add Blue Underline Annotation to PDF
//
// Demonstrates loading a PDF, creating an UnderlineAnnotation with a title and blue color, adding
// it to the first page, and saving the result.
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
        const string outputPath = "DraftUnderlined.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least one page
            if (doc.Pages.Count == 0)
            {
                Console.Error.WriteLine("The PDF has no pages.");
                return;
            }

            // Define the rectangle where the underline will appear (coordinates in points)
            // Adjust llx, lly, urx, ury as needed for your specific PDF content
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 520);

            // Create the underline annotation
            UnderlineAnnotation underline = new UnderlineAnnotation(doc.Pages[1], rect)
            {
                Title = "Review",                     // Title displayed in the annotation popup
                Color = Aspose.Pdf.Color.Blue,        // Blue annotation color (cross‑platform)
                // Optional: set the contents that appear in the popup
                Contents = "Please review this section."
            };

            // Add the annotation to the first page's annotation collection
            doc.Pages[1].Annotations.Add(underline);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Underlined PDF saved as '{outputPath}'.");
    }
}