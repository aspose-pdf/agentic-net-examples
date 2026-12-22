// Add Red Text Annotation to PDF Page
//
// Loads an existing PDF, creates a red text annotation on page 2, and saves the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "annotated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the existing PDF document
        Document doc = new Document(inputPath);

        // Define the rectangle where the annotation will appear (llx, lly, urx, ury)
        // Coordinates are in points (1/72 inch).
        Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 200, 550);

        // Create a TextAnnotation on page 2
        // The TextAnnotation constructor expects the target Page and the bounds rectangle.
        TextAnnotation textAnno = new TextAnnotation(doc.Pages[2], rect)
        {
            Title    = "Note",
            Contents = "This is a red text annotation on page 2.",
            Color    = Aspose.Pdf.Color.Red, // Set annotation color to red
            Open     = true,                  // Open the annotation by default
            Icon     = TextIcon.Note           // Optional icon
        };

        // Add the annotation to page 2
        doc.Pages[2].Annotations.Add(textAnno);

        // Save the modified PDF
        doc.Save(outputPath);

        Console.WriteLine($"Annotated PDF saved to '{outputPath}'.");
    }
}
