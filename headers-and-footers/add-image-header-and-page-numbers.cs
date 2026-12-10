// Add Image Header and Custom Page Numbers to PDF
//
// Demonstrates loading a PDF, inserting an image as a header on each page, adding page numbers that
// start at 10, and saving the modified document.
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
        const string inputPdfPath   = "input.pdf";
        const string headerImgPath  = "header.png";   // image to use as header
        const string outputPdfPath  = "output.pdf";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(headerImgPath))
        {
            Console.Error.WriteLine($"Header image not found: {headerImgPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Iterate pages using 1‑based indexing (Aspose.Pdf requirement)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // ----- Add image header -----
                ImageStamp headerStamp = new ImageStamp(headerImgPath)
                {
                    // Place at the top of the page, spanning the full width
                    Background = false,
                    TopMargin = 0,
                    LeftMargin = 0,
                    // Scale the image to page width while preserving aspect ratio
                    Width = page.PageInfo.Width,
                    // Height is calculated automatically when Width is set
                };
                page.AddStamp(headerStamp);

                // ----- Add page number (starting at 10) -----
                int pageNumber = 10 + (i - 1);
                TextStamp numberStamp = new TextStamp(pageNumber.ToString())
                {
                    // Position at bottom‑right corner
                    HorizontalAlignment = HorizontalAlignment.Right,
                    VerticalAlignment   = VerticalAlignment.Bottom,
                    RightMargin = 20,
                    BottomMargin = 20,
                };
                // Configure the text appearance via the read‑only TextState object
                numberStamp.TextState.FontSize = 12;
                numberStamp.TextState.ForegroundColor = Aspose.Pdf.Color.Black;

                page.AddStamp(numberStamp);
            }

            // Save the modified PDF (output format is PDF by default)
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF saved with header and page numbers to '{outputPdfPath}'.");
    }
}
