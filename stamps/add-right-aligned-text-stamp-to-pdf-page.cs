using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // HorizontalAlignment, TextState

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
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("The document has fewer than 5 pages.");
                return;
            }

            // Create a TextStamp and configure its appearance via TextState and alignment properties
            TextStamp stamp = new TextStamp("Sample Text")
            {
                HorizontalAlignment = HorizontalAlignment.Right
            };
            // Formatting must be applied through the TextState object
            stamp.TextState.FontSize = 22;
            stamp.TextState.ForegroundColor = Color.FromRgb(128, 0, 0); // Maroon

            // Add the stamp to page 5 (pages are 1‑based)
            Page page = doc.Pages[5];
            page.AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
