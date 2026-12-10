// Add Footer and Page Numbers to PDF
//
// Loads an existing PDF, adds a centered footer text and a right‑aligned page number on each page
// with a 15‑point bottom margin, then saves the modified document.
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
        const string footerText = "Confidential Document";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            int pageCount = doc.Pages.Count;

            // Iterate pages using 1‑based indexing (Aspose.Pdf requirement)
            for (int i = 1; i <= pageCount; i++)
            {
                Page page = doc.Pages[i];

                // ----- Centered footer text -----
                TextFragment footer = new TextFragment(footerText);
                footer.TextState.FontSize = 10;
                footer.TextState.Font = FontRepository.FindFont("Arial");
                footer.TextState.HorizontalAlignment = HorizontalAlignment.Center;
                // Position Y = 15 points from bottom, X = page width / 2 (centered)
                footer.Position = new Position(page.PageInfo.Width / 2, 15);
                page.Paragraphs.Add(footer);

                // ----- Page number (right‑aligned) -----
                string pageNumber = $"Page {i} of {pageCount}";
                TextFragment pageNumFragment = new TextFragment(pageNumber);
                pageNumFragment.TextState.FontSize = 10;
                pageNumFragment.TextState.Font = FontRepository.FindFont("Arial");
                pageNumFragment.TextState.HorizontalAlignment = HorizontalAlignment.Right;
                // Position Y = 15 points from bottom, X = page width - 15 (right margin)
                pageNumFragment.Position = new Position(page.PageInfo.Width - 15, 15);
                page.Paragraphs.Add(pageNumFragment);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with footers and page numbers to '{outputPath}'.");
    }
}