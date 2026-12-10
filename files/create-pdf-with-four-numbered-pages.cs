// Create PDF with Four Numbered Pages
//
// Shows how to generate a PDF, add four pages, insert a page number text fragment on each page, and
// save the file using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Files), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "FourNumberedPages.pdf";

        // Create a new PDF document and ensure deterministic disposal
        using (Document doc = new Document())
        {
            // Add four pages and place a label on each page
            for (int i = 1; i <= 4; i++)
            {
                // Add a new page (pages are 1‑based)
                Page page = doc.Pages.Add();

                // Create a text fragment with the page number
                TextFragment tf = new TextFragment($"Page {i}");

                // Position the text (adjust coordinates as needed)
                tf.Position = new Position(200, 800);

                // Add the text fragment to the page's paragraph collection
                page.Paragraphs.Add(tf);
            }

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}