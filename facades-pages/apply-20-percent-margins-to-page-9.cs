using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output_margins.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF to obtain page dimensions and modify margins
        using (Document doc = new Document(inputPath))
        {
            if (doc.Pages.Count < 9)
            {
                Console.Error.WriteLine("The document has fewer than 9 pages.");
                return;
            }

            // Page indices are 1‑based
            Page page9 = doc.Pages[9];

            // Calculate 20 % of width and height for margins
            double pageWidth  = page9.MediaBox.URX - page9.MediaBox.LLX;
            double pageHeight = page9.MediaBox.URY - page9.MediaBox.LLY;
            double marginX    = pageWidth  * 0.20; // left & right
            double marginY    = pageHeight * 0.20; // top & bottom

            // Apply margins using PageInfo.Margin (available on Document pages)
            page9.PageInfo.Margin = new MarginInfo
            {
                Left   = marginX,
                Right  = marginX,
                Top    = marginY,
                Bottom = marginY
            };

            // Save the modified PDF
            doc.Save(outputPath);
            Console.WriteLine($"20 % margins applied to page 9. Saved as '{outputPath}'.");
        }
    }
}
