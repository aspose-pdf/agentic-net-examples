// Add Multiple Text Annotations to PDF Pages
//
// Demonstrates how to add several TextAnnotation objects with custom titles and contents to
// specific pages of a PDF and then save the modified document.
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
        const string outputPath = "annotated_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Define annotations to add: page number (1‑based), title, and content
            var annotations = new[]
            {
                new { Page = 1, Title = "Note 1", Content = "First annotation on page 1." },
                new { Page = 2, Title = "Reminder", Content = "Second annotation on page 2." },
                new { Page = 3, Title = "Important", Content = "Third annotation on page 3." }
            };

            foreach (var a in annotations)
            {
                // Ensure the requested page exists
                if (a.Page < 1 || a.Page > doc.Pages.Count)
                {
                    Console.WriteLine($"Skipping annotation for non‑existent page {a.Page}.");
                    continue;
                }

                Page page = doc.Pages[a.Page];

                // Define the rectangle where the annotation will appear (llx, lly, urx, ury)
                // Fully qualified to avoid ambiguity with System.Drawing.Rectangle
                Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

                // Create the TextAnnotation, set its properties, and add it to the page
                TextAnnotation txtAnn = new TextAnnotation(page, rect)
                {
                    Title    = a.Title,
                    Contents = a.Content,
                    Open     = true,                     // annotation window open by default
                    Icon     = TextIcon.Note               // use the standard note icon
                };

                page.Annotations.Add(txtAnn);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Annotations added and PDF saved to '{outputPath}'.");
    }
}