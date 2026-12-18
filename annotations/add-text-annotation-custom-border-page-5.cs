// Add Text Annotation with Custom Border to PDF Page
//
// Demonstrates how to place a TextAnnotation on page five of a PDF, set a custom red border color
// and width, and save the modified document using Aspose.Pdf.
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

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least five pages
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("The document does not contain a page 5.");
                return;
            }

            // Define the rectangle where the annotation will appear (llx, lly, urx, ury)
            Rectangle rect = new Rectangle(100, 500, 300, 550);

            // Create the TextAnnotation on page 5
            TextAnnotation annotation = new TextAnnotation(doc.Pages[5], rect)
            {
                Title    = "Note Title",
                Contents = "This is a custom text annotation with a red border.",
                Open     = true,
                Icon     = TextIcon.Note,
                // Border (stroke) colour – the Border class itself has no Color property
                Color    = Aspose.Pdf.Color.FromRgb(1.0, 0.0, 0.0) // red
            };

            // Set custom border width (the colour is taken from the annotation's Color property)
            annotation.Border = new Border(annotation) { Width = 2 };

            // Add the annotation to the page's annotation collection
            doc.Pages[5].Annotations.Add(annotation);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Text annotation added to page 5 and saved as '{outputPath}'.");
    }
}
