// Add Header Image and Footer Text to PDF Pages
//
// Demonstrates loading a PDF, inserting a centered header image and a centered footer text on each
// page, then saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Headers and footers), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string headerImagePath = "header.png";
        const string footerText = "Confidential – Footer Text";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(headerImagePath))
        {
            Console.Error.WriteLine($"Header image not found: {headerImagePath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPdfPath))
        {
            // Iterate pages using 1‑based indexing (Aspose.Pdf rule).
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // ---------- Header: add image using ImageStamp (core API) ----------
                var headerStamp = new ImageStamp(headerImagePath)
                {
                    // Position the image at the top‑center of the page.
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Top,
                    // Optional size constraints (points).
                    Width = 100,
                    Height = 50,
                    // Ensure the stamp is placed in the header area (no overlap with content).
                    TopMargin = 10
                };
                page.AddStamp(headerStamp);

                // ---------- Footer: add text fragment ----------
                TextFragment tf = new TextFragment(footerText)
                {
                    // Position the text near the bottom of the page.
                    Position = new Position(0, 20) // X = 0 (centered), Y = 20 points from bottom
                };
                tf.TextState.HorizontalAlignment = HorizontalAlignment.Center;
                tf.TextState.FontSize = 12;
                tf.TextState.Font = FontRepository.FindFont("Arial");
                tf.TextState.ForegroundColor = Aspose.Pdf.Color.Gray;
                page.Paragraphs.Add(tf);
            }

            // Save the modified PDF.
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF saved with header image and footer text to '{outputPdfPath}'.");
    }
}
