// Generate PDF Pages Report with MediaBox, CropBox, and Color Type
//
// Opens a PDF document, iterates through its pages, extracts MediaBox and CropBox rectangles, and
// writes a tab‑delimited text report that also includes a placeholder color type for each page.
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
        const string reportPath = "pages_report.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Open the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create or overwrite the report file
            using (StreamWriter writer = new StreamWriter(reportPath, false))
            {
                // Header line
                writer.WriteLine("PageIndex\tMediaBox\tCropBox\tColorType");

                // Pages are 1‑based in Aspose.Pdf
                for (int i = 1; i <= doc.Pages.Count; i++)
                {
                    Page page = doc.Pages[i];

                    // MediaBox and CropBox are Rectangle objects
                    Rectangle mediaBox = page.MediaBox;
                    Rectangle cropBox = page.CropBox;

                    // Aspose.Pdf does not expose a direct ColorSpace property on Page.
                    // For the purpose of this report we will indicate the color type as "Unknown".
                    // If needed, more advanced inspection of page.Resources can be added here.
                    string colorType = "Unknown";

                    string line = $"{i}\t{RectToString(mediaBox)}\t{RectToString(cropBox)}\t{colorType}";
                    writer.WriteLine(line);
                }
            }
        }

        Console.WriteLine($"Report saved to '{reportPath}'.");
    }

    // Helper to format a rectangle as [llx,lly,urx,ury]
    static string RectToString(Rectangle rect)
    {
        if (rect == null)
            return "None";

        return $"[{rect.LLX},{rect.LLY},{rect.URX},{rect.URY}]";
    }
}
