// Add Background Text Stamp to Odd Pages of a PDF
//
// Demonstrates loading a PDF, creating a semi‑transparent text stamp, applying it as a background
// to every odd‑numbered page, and saving the stamped document.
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
        const string inputPath  = "brochure.pdf";
        const string outputPath = "brochure_odd_bg.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the source PDF
        Document doc = new Document(inputPath);

        // Configure the text stamp
        TextStamp stamp = new TextStamp("Confidential")
        {
            Background = true,                                   // make it a background stamp
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment   = VerticalAlignment.Center,
            Opacity = 0.3f                                      // semi‑transparent
        };
        // Text appearance
        stamp.TextState.FontSize = 72;
        stamp.TextState.FontStyle = FontStyles.Bold;            // FontStyles lives in Aspose.Pdf.Text
        stamp.TextState.ForegroundColor = Color.FromRgb(0.8, 0.8, 0.8);

        // Add the stamp to every odd‑numbered page
        for (int page = 1; page <= doc.Pages.Count; page += 2)
        {
            doc.Pages[page].AddStamp(stamp);
        }

        // Save the stamped PDF
        doc.Save(outputPath);

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
