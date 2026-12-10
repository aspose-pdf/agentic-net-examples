// Add Page Numbers to PDF Using Aspose.Pdf
//
// Demonstrates loading a PDF, iterating through its pages, and adding a bottom‑right page number
// using a Courier font of size 10, then saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Headers and footers), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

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
            // Iterate pages using 1‑based indexing (Aspose.Pdf requirement)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Create a text fragment containing the page number
                TextFragment pageNumber = new TextFragment(i.ToString());

                // Set font to Courier, size 10
                pageNumber.TextState.Font = FontRepository.FindFont("Courier");
                pageNumber.TextState.FontSize = 10;

                // Position the number near the bottom‑right corner of the page
                // Adjust coordinates as needed (origin is lower‑left)
                double margin = 20; // distance from edges
                double x = page.PageInfo.Width - margin;
                double y = margin;
                pageNumber.Position = new Position(x, y);
                pageNumber.HorizontalAlignment = HorizontalAlignment.Right;

                // Add the fragment to the page's paragraph collection
                page.Paragraphs.Add(pageNumber);
            }

            // Save the modified PDF (still inside the using block)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Page numbers added and saved to '{outputPath}'.");
    }
}