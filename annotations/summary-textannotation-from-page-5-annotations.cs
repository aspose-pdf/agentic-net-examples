// Create Summary TextAnnotation from Page 5 Annotations
//
// Loads a PDF, extracts the titles of all markup annotations on page five, creates a TextAnnotation
// that summarizes those titles, adds it to the page, and saves the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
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

        try
        {
            // Wrap Document in a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Ensure the document has at least five pages (1‑based indexing)
                if (doc.Pages.Count < 5)
                {
                    Console.Error.WriteLine("Document contains fewer than 5 pages.");
                    return;
                }

                // Retrieve page five
                Page page5 = doc.Pages[5];

                // Gather titles of all existing markup annotations on page five
                var titles = page5.Annotations
                                 .OfType<MarkupAnnotation>()
                                 .Select(m => m.Title ?? string.Empty)
                                 .Where(t => !string.IsNullOrEmpty(t))
                                 .ToList();

                // Create a summary string
                string summary = titles.Count > 0
                                 ? "Annotations: " + string.Join(", ", titles)
                                 : "No annotations on page 5.";

                // Define rectangle for the new TextAnnotation (left, bottom, right, top)
                Rectangle rect = new Rectangle(100, 700, 400, 750);

                // Create the summary TextAnnotation
                TextAnnotation summaryAnnotation = new TextAnnotation(page5, rect)
                {
                    Title = "Summary",
                    Contents = summary,
                    Open = true,
                    Icon = TextIcon.Note
                };

                // Add the new annotation to the page
                page5.Annotations.Add(summaryAnnotation);

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Saved modified PDF to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
