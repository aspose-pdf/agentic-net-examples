// Export PDF Page Box Coordinates to CSV
//
// Shows how to open a PDF with Aspose.Pdf, retrieve the TrimBox, ArtBox, and BleedBox of specific
// pages, and write their coordinates to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string csvPath = "boxes.csv";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document – Document provides access to page boxes.
        Document pdfDoc = new Document(inputPath);

        using (StreamWriter writer = new StreamWriter(csvPath))
        {
            writer.WriteLine("PageNumber,BoxType,LLX,LLY,URX,URY");

            // Page 4 – TrimBox
            var page4 = pdfDoc.Pages[4]; // Pages collection is 1‑based
            var trimBox = page4.TrimBox;
            writer.WriteLine($"4,TrimBox,{trimBox.LLX},{trimBox.LLY},{trimBox.URX},{trimBox.URY}");

            // Page 5 – ArtBox
            var page5 = pdfDoc.Pages[5];
            var artBox = page5.ArtBox;
            writer.WriteLine($"5,ArtBox,{artBox.LLX},{artBox.LLY},{artBox.URX},{artBox.URY}");

            // Page 6 – BleedBox
            var page6 = pdfDoc.Pages[6];
            var bleedBox = page6.BleedBox;
            writer.WriteLine($"6,BleedBox,{bleedBox.LLX},{bleedBox.LLY},{bleedBox.URX},{bleedBox.URY}");
        }

        Console.WriteLine($"Box information exported to '{csvPath}'.");
    }
}