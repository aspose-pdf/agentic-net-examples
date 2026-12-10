// Add Local Hyperlink to Page 20 in PDF
//
// Demonstrates loading a PDF, creating a TextFragment as visible link text, adding a LinkAnnotation
// with a GoToAction to navigate to page 20, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;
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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 20 pages
            if (doc.Pages.Count < 20)
            {
                Console.Error.WriteLine("The document does not contain page 20.");
                return;
            }

            // Get page 20 (Aspose.Pdf uses 1‑based indexing)
            Page page20 = doc.Pages[20];

            // Create a TextFragment that will act as the visible hyperlink text
            TextFragment linkFragment = new TextFragment("Go to page 20")
            {
                Position = new Position(100, 700)
            };
            page20.Paragraphs.Add(linkFragment);

            // Define a rectangle that covers the text fragment. If the fragment's
            // Rectangle property is populated you could use it; otherwise we approximate.
            Aspose.Pdf.Rectangle linkRect = linkFragment.Rectangle ?? new Aspose.Pdf.Rectangle(100, 680, 200, 720);

            // Create a LinkAnnotation that points to page 20 (local destination)
            LinkAnnotation link = new LinkAnnotation(page20, linkRect)
            {
                Action = new GoToAction(doc.Pages[20]) // local page navigation
            };

            // Add the annotation to the page
            page20.Annotations.Add(link);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Hyperlink added and PDF saved to '{outputPath}'.");
    }
}
