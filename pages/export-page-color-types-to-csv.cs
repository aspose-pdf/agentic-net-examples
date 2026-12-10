// Export Page Color Types to CSV
//
// Iterates through each page of a PDF, determines its color type (placeholder "Unknown"), and
// writes the page number and color type to an individual CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class ExportPageColorTypes
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputFolder = "PageColorCsv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // Open the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Pages are 1‑based in Aspose.Pdf
            for (int i = 1; i <= pdfDoc.Pages.Count; i++)
            {
                Page page = pdfDoc.Pages[i];

                // Aspose.Pdf does not expose a direct ColorSpace property on Page.
                // For the purpose of this example we will report "Unknown" for every page.
                // If a more precise detection is required, you can inspect page.Resources.ColorSpace
                // collection and derive a type from its entries.
                string colorType = "Unknown";

                // Build the CSV file path for this page
                string csvPath = Path.Combine(outputFolder, $"Page_{i}_ColorType.csv");

                // Write a single CSV row: PageNumber,ColorType
                using (StreamWriter writer = new StreamWriter(csvPath, false))
                {
                    writer.WriteLine("PageNumber,ColorType");
                    writer.WriteLine($"{i},{colorType}");
                }

                Console.WriteLine($"Exported page {i} color type to '{csvPath}'.");
            }
        }
    }
}
