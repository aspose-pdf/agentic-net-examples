// Rotate Multi-line TextStamp on PDF Page 4
//
// Loads a PDF, creates a multi-line TextStamp, rotates it 30 degrees, centers it on page 4, and
// saves the result.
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
        const string outputPath = "rotated_stamp.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF, apply a rotated multi-line TextStamp on page 4, and save.
        using (Document doc = new Document(inputPath))
        {
            // Create a TextStamp with multiple lines.
            TextStamp stamp = new TextStamp("First line\r\nSecond line\r\nThird line");

            // Configure text appearance.
            stamp.TextState.FontSize = 12;
            stamp.TextState.Font = FontRepository.FindFont("Arial");
            stamp.TextState.ForegroundColor = Aspose.Pdf.Color.Black;

            // Rotate the stamp 30 degrees.
            stamp.RotateAngle = 30f;

            // Optional positioning (centered on the page).
            stamp.HorizontalAlignment = HorizontalAlignment.Center;
            stamp.VerticalAlignment = VerticalAlignment.Center;

            // Ensure the document has at least 4 pages (1‑based indexing).
            if (doc.Pages.Count >= 4)
            {
                // Add the stamp to page 4.
                doc.Pages[4].AddStamp(stamp);
            }
            else
            {
                Console.Error.WriteLine("The document contains fewer than 4 pages.");
            }

            // Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Rotated TextStamp applied and saved to '{outputPath}'.");
    }
}
