// Add Left-Aligned Text Stamp to PDF Page
//
// Shows how to load a PDF, create a TextStamp with left horizontal alignment, center vertical
// alignment, and font size 18, add it to the first page, and save the modified document.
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

        using (Document doc = new Document(inputPath))
        {
            // Create a text stamp with desired alignment and font size
            TextStamp stamp = new TextStamp("Sample Text");
            stamp.HorizontalAlignment = HorizontalAlignment.Left;
            // Correct enum member: Aspose.Pdf.VerticalAlignment uses Center, not Middle
            stamp.VerticalAlignment = VerticalAlignment.Center;
            stamp.TextState.FontSize = 18;

            // Add the stamp to the first page (1‑based indexing)
            doc.Pages[1].AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved stamped PDF to '{outputPath}'.");
    }
}
