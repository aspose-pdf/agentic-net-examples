// Add Text Annotation with Custom Icon and Border to PDF Page
//
// Demonstrates how to add a TextAnnotation with a custom icon and a custom border to the sixth page
// of a PDF document and save the changes.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Wrap Document in a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least six pages
            if (doc.Pages.Count < 6)
            {
                Console.Error.WriteLine("The document does not contain page 6.");
                return;
            }

            // Get page six (Aspose.Pdf uses 1‑based indexing)
            Page pageSix = doc.Pages[6];

            // Define the annotation rectangle (llx, lly, urx, ury)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Create the TextAnnotation with the rectangle
            TextAnnotation annotation = new TextAnnotation(pageSix, rect)
            {
                Title    = "Note Title",
                Contents = "This is a custom text annotation with a custom icon and border.",
                Open     = true,
                // Choose a built‑in icon (e.g., Comment, Key, Note, etc.)
                Icon     = TextIcon.Comment,
                // Set the border colour (the Border class does not expose a colour property)
                Color    = Aspose.Pdf.Color.Black
            };

            // Set custom border: solid black line, width 2
            // Border requires the parent annotation in its constructor
            annotation.Border = new Border(annotation) { Width = 2 };

            // Add the annotation to the page's annotation collection
            pageSix.Annotations.Add(annotation);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Text annotation added to page 6 and saved as '{outputPath}'.");
    }
}
