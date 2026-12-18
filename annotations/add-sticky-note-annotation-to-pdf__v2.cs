// Add Sticky Note Annotation to PDF Page
//
// Demonstrates loading a PDF, creating a sticky‑note (text) annotation on a specific page, and
// saving the modified document.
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
        const int    pageNumber = 5;               // 1‑based page index
        const string noteTitle   = "Review Note";
        const string noteText    = "Please check this section.";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the requested page exists
            if (pageNumber < 1 || pageNumber > doc.Pages.Count)
            {
                Console.Error.WriteLine($"Page {pageNumber} is out of range. Document has {doc.Pages.Count} pages.");
                return;
            }

            Page page = doc.Pages[pageNumber];

            // Define the rectangle where the sticky note will appear (coordinates in points)
            // Fully qualified to avoid ambiguity with System.Drawing.Rectangle
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 700, 150, 750);

            // Create a text (sticky) annotation
            TextAnnotation sticky = new TextAnnotation(page, rect)
            {
                Title    = noteTitle,
                Contents = noteText,
                Open     = true,                     // open by default when the PDF is opened
                Icon     = TextIcon.Note               // standard sticky‑note icon
            };

            // Add the annotation to the page
            page.Annotations.Add(sticky);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Sticky annotation added on page {pageNumber} and saved to '{outputPath}'.");
    }
}