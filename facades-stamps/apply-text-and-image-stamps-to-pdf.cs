// Apply Text and Image Stamps to PDF
//
// Shows how to load a PDF with Aspose.Pdf, add a text watermark to every page, place an image stamp
// on a specific page, and save the combined document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string inputPath  = "presentation.pdf";
        const string outputPath = "combined.pdf";
        const string imagePath  = "logo.png"; // image to stamp on page 2

        // Verify required files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        try
        {
            // Load the PDF using the core Document API (required for TextStamp/ImageStamp)
            Document pdfDoc = new Document(inputPath);

            // ---------- Text stamp applied to all pages ----------
            TextStamp txtStamp = new TextStamp("Confidential")
            {
                // Position the stamp at the top‑right corner of each page
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment   = VerticalAlignment.Top,
                XIndent = 10,
                YIndent = 10,
                Background = true,
                Opacity = 0.5f
            };
            txtStamp.TextState.Font = FontRepository.FindFont("Arial");
            txtStamp.TextState.FontSize = 24;
            txtStamp.TextState.FontStyle = FontStyles.Bold;
            txtStamp.TextState.ForegroundColor = Color.Red;

            // Apply the text stamp to every page
            foreach (Page page in pdfDoc.Pages)
            {
                page.AddStamp(txtStamp);
            }

            // ---------- Image stamp applied only to page 2 ----------
            ImageStamp imgStamp = new ImageStamp(imagePath)
            {
                // Position the stamp at the bottom‑left corner of page 2
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment   = VerticalAlignment.Bottom,
                XIndent = 20,
                YIndent = 20,
                Background = false,
                Opacity = 0.8f
            };

            // Ensure the document has at least two pages
            if (pdfDoc.Pages.Count >= 2)
            {
                pdfDoc.Pages[2].AddStamp(imgStamp);
            }
            else
            {
                Console.Error.WriteLine("The input PDF has fewer than 2 pages; image stamp not applied.");
            }

            // Save the modified PDF to the output file
            pdfDoc.Save(outputPath);

            Console.WriteLine($"Stamps applied successfully. Output saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing PDF: {ex.Message}");
        }
    }
}
