// Add Image and Text Stamps to a PDF Page
//
// Demonstrates loading a PDF, creating an ImageStamp and a TextStamp, positioning them on page 7,
// and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // Added for FontStyles enum

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string imagePath  = "stamp.png";
        const string stampText  = "Confidential";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Verify that page 7 exists (Aspose.Pdf uses 1‑based indexing)
                if (doc.Pages.Count < 7)
                {
                    Console.Error.WriteLine("The document has fewer than 7 pages.");
                    return;
                }

                // Create an image stamp
                ImageStamp imgStamp = new ImageStamp(imagePath)
                {
                    Background          = false, // overlay on top of page content
                    Opacity             = 0.5,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment   = VerticalAlignment.Center
                };

                // Create a text stamp
                TextStamp txtStamp = new TextStamp(stampText)
                {
                    Background          = false,
                    Opacity             = 0.7,
                    HorizontalAlignment = HorizontalAlignment.Right,
                    VerticalAlignment   = VerticalAlignment.Bottom
                };
                txtStamp.TextState.FontSize = 24;
                txtStamp.TextState.FontStyle = FontStyles.Bold; // Fixed: FontStyles now resolved via Aspose.Pdf.Text
                txtStamp.TextState.ForegroundColor = Aspose.Pdf.Color.FromRgb(1, 0, 0); // red

                // Apply both stamps to page 7
                Page page7 = doc.Pages[7];
                page7.AddStamp(imgStamp);
                page7.AddStamp(txtStamp);

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Stamps added and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
