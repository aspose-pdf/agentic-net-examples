// Add Background Images to Specific PDF Pages
//
// Shows how to load an existing PDF, apply different background images to individual pages using
// ImageStamp, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Backgrounds), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath  = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string bgImagePage1  = "background1.jpg";
        const string bgImagePage2  = "background2.jpg";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(bgImagePage1) || !File.Exists(bgImagePage2))
        {
            Console.Error.WriteLine("One or both background images not found.");
            return;
        }

        try
        {
            // Load the existing PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPdfPath))
            {
                // ---- Add background image to the first page ----
                ImageStamp stamp1 = new ImageStamp(bgImagePage1)
                {
                    // Mark as background so it appears behind existing content
                    Background = true,
                    // Optional alignment settings
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment   = VerticalAlignment.Center,
                    // Resize the stamp to fill the page (Scale property does not exist)
                    Width  = doc.Pages[1].PageInfo.Width,
                    Height = doc.Pages[1].PageInfo.Height
                };
                // Pages are 1‑based indexed
                doc.Pages[1].AddStamp(stamp1);

                // ---- Add background image to the second page ----
                ImageStamp stamp2 = new ImageStamp(bgImagePage2)
                {
                    Background = true,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment   = VerticalAlignment.Center,
                    Width  = doc.Pages[2].PageInfo.Width,
                    Height = doc.Pages[2].PageInfo.Height
                };
                doc.Pages[2].AddStamp(stamp2);

                // Save the modified PDF
                doc.Save(outputPdfPath);
            }

            Console.WriteLine($"PDF saved with background images to '{outputPdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
