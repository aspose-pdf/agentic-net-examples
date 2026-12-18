// Add Hidden Caret Annotation to PDF Page
//
// Shows how to load a PDF, create a hidden caret annotation with a subject on page 4, add it to the
// page, and save the modified document.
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 4 pages
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("The document has fewer than 4 pages.");
                return;
            }

            // Page indexing in Aspose.Pdf is 1‑based
            Page page = doc.Pages[4];

            // Define the annotation rectangle (llx, lly, urx, ury)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 200, 600);

            // Create the CaretAnnotation on the specified page
            CaretAnnotation caret = new CaretAnnotation(page, rect)
            {
                Subject = "Comment",
                Flags   = AnnotationFlags.Hidden   // Mark the annotation as hidden
            };

            // Add the annotation to the page's annotation collection
            page.Annotations.Add(caret);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Caret annotation added and saved to '{outputPath}'.");
    }
}