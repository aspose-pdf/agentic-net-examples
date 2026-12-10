// Add Header Text to All PDF Pages
//
// Shows how to load a PDF with Aspose.Pdf, add a text header fragment to each page, and save the
// modified document.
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
        const string headerText = "Document Header";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Pages are 1‑based in Aspose.Pdf
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Create a text fragment that will serve as the header
                TextFragment header = new TextFragment(headerText);
                header.TextState.FontSize = 14;
                header.TextState.Font = FontRepository.FindFont("Arial");
                header.TextState.ForegroundColor = Color.Black; // Aspose.Pdf.Color, not System.Drawing

                // Position the header near the top of the page
                // Y coordinate is measured from the bottom, so subtract from page height
                header.Position = new Position(50, page.PageInfo.Height - 50);

                // Add the fragment to the page's paragraph collection
                page.Paragraphs.Add(header);
            }

            // Save the modified document as PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Header added to all pages and saved as '{outputPath}'.");
    }
}