// Add Rotated Text Stamp to Specific PDF Pages
//
// Demonstrates loading a PDF, creating a red bold text stamp, rotating it 90°, applying it to pages
// 3‑7, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "invoice.pdf";
        const string outputPath = "invoice_rotated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Create a text stamp
            TextStamp stamp = new TextStamp("CONFIDENTIAL");
            stamp.TextState.FontSize = 24;
            stamp.TextState.FontStyle = FontStyles.Bold;
            stamp.TextState.ForegroundColor = Aspose.Pdf.Color.Red;
            stamp.RotateAngle = 90f; // rotate 90 degrees
            stamp.HorizontalAlignment = HorizontalAlignment.Center;
            stamp.VerticalAlignment = VerticalAlignment.Center;

            // Apply the stamp to pages 3 through 7 (1‑based page numbers)
            for (int pageNumber = 3; pageNumber <= 7; pageNumber++)
            {
                if (pageNumber <= doc.Pages.Count)
                {
                    doc.Pages[pageNumber].AddStamp(stamp);
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved rotated stamped PDF to '{outputPath}'.");
    }
}
