// Add Background Text Stamp to Page 3 of a PDF
//
// Demonstrates loading a PDF, creating a background TextStamp as a watermark, and applying it to
// the third page before saving the document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 3 pages
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document has fewer than 3 pages.");
                return;
            }

            // Create a TextStamp with the desired background text
            TextStamp stamp = new TextStamp("CONFIDENTIAL")
            {
                // Place the stamp in the centre of the page
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment   = VerticalAlignment.Center,
                Background = true,
                // Rotate the stamp for a watermark effect (use RotateAngle, not Rotation)
                RotateAngle = 45f
            };

            // Configure the read‑only TextState object returned by TextStamp.TextState
            stamp.TextState.FontSize = 72;
            stamp.TextState.FontStyle = FontStyles.Bold;
            stamp.TextState.Font = FontRepository.FindFont("Arial");
            stamp.TextState.ForegroundColor = Color.FromRgb(0.8, 0.8, 0.8); // light gray

            // Page indexing in Aspose.Pdf is 1‑based; page 3 is doc.Pages[3]
            Page page3 = doc.Pages[3];
            page3.AddStamp(stamp); // AddStamp works per‑page, not on the collection

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
