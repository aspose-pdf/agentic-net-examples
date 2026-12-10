// Export PDF Page Boxes to CSV
//
// Shows how to read the ArtBox, BleedBox, CropBox, MediaBox, TrimBox, and Rect of each PDF page
// using Aspose.Pdf and write the values to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;

class ExportPageBoxesToCsv
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "page_boxes.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Use a StringBuilder to compose CSV content
        StringBuilder csvBuilder = new StringBuilder();

        // CSV header
        csvBuilder.AppendLine(
            "PageNumber," +
            "ArtBox_LLX,ArtBox_LLY,ArtBox_URX,ArtBox_URY," +
            "BleedBox_LLX,BleedBox_LLY,BleedBox_URX,BleedBox_URY," +
            "CropBox_LLX,CropBox_LLY,CropBox_URX,CropBox_URY," +
            "MediaBox_LLX,MediaBox_LLY,MediaBox_URX,MediaBox_URY," +
            "TrimBox_LLX,TrimBox_LLY,TrimBox_URX,TrimBox_URY," +
            "Rect_LLX,Rect_LLY,Rect_URX,Rect_URY"
        );

        // Wrap Document in a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Pages are 1‑based (see global rule)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Helper to format a rectangle as four comma‑separated values
                string FormatRect(Aspose.Pdf.Rectangle rect) =>
                    $"{rect.LLX},{rect.LLY},{rect.URX},{rect.URY}";

                // Build CSV line for the current page
                string line = $"{i}," +
                              $"{FormatRect(page.ArtBox)}," +
                              $"{FormatRect(page.BleedBox)}," +
                              $"{FormatRect(page.CropBox)}," +
                              $"{FormatRect(page.MediaBox)}," +
                              $"{FormatRect(page.TrimBox)}," +
                              $"{FormatRect(page.Rect)}";

                csvBuilder.AppendLine(line);
            }
        }

        // Write the CSV content to the output file
        File.WriteAllText(outputCsvPath, csvBuilder.ToString(), Encoding.UTF8);
        Console.WriteLine($"Page box data exported to '{outputCsvPath}'.");
    }
}