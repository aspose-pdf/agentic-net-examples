// Rotate and Resize PDF Page 2
//
// Opens a PDF, rotates the second page 90° clockwise, changes its dimensions to 600 × 800 points,
// and saves the modified document as RotateResize2.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "RotateResize2.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Open the PDF with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that a second page exists (pages are 1‑based)
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The document does not contain a second page.");
                return;
            }

            // Access page 2
            Page page2 = doc.Pages[2];

            // Rotate 90 degrees clockwise using the Rotation enum
            page2.Rotate = Rotation.on90;

            // Resize to 600 x 800 points
            page2.PageInfo.Width = 600;
            page2.PageInfo.Height = 800;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Rotated and resized PDF saved to '{outputPath}'.");
    }
}
