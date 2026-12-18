// Add Caret Annotations with Titles to PDF Pages
//
// Demonstrates loading a PDF, creating three CaretAnnotation objects with distinct titles on pages
// 1‑3, and saving the modified document.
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
        const string outputPath = "output_caret.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least three pages
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document must contain at least 3 pages.");
                return;
            }

            // Helper to create a CaretAnnotation on a given page
            CaretAnnotation CreateCaret(int pageNumber, string title, string contents, double llx, double lly, double urx, double ury)
            {
                // Define the annotation rectangle (lower‑left x/y, upper‑right x/y)
                Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(llx, lly, urx, ury);

                // Create the annotation and set its properties
                CaretAnnotation caret = new CaretAnnotation(doc.Pages[pageNumber], rect)
                {
                    Title    = title,      // distinct title for each annotation
                    Contents = contents,   // optional tooltip text
                    // Optional visual styling
                    // Color = Aspose.Pdf.Color.LightGray,
                    // Opacity = 0.5
                };

                return caret;
            }

            // Add a caret annotation to page 1
            CaretAnnotation caret1 = CreateCaret(
                pageNumber: 1,
                title: "Note for Page 1",
                contents: "This is a caret annotation on page 1.",
                llx: 100, lly: 700, urx: 120, ury: 720);
            doc.Pages[1].Annotations.Add(caret1);

            // Add a caret annotation to page 2
            CaretAnnotation caret2 = CreateCaret(
                pageNumber: 2,
                title: "Note for Page 2",
                contents: "This is a caret annotation on page 2.",
                llx: 150, lly: 650, urx: 170, ury: 670);
            doc.Pages[2].Annotations.Add(caret2);

            // Add a caret annotation to page 3
            CaretAnnotation caret3 = CreateCaret(
                pageNumber: 3,
                title: "Note for Page 3",
                contents: "This is a caret annotation on page 3.",
                llx: 200, lly: 600, urx: 220, ury: 620);
            doc.Pages[3].Annotations.Add(caret3);

            // Save the modified PDF while the Document is still alive
            doc.Save(outputPath);
        }

        Console.WriteLine($"Caret annotations added and saved to '{outputPath}'.");
    }
}