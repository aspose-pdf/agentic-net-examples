// Extract PDF Page Dimensions to CSV
//
// The example opens a PDF with Aspose.Pdf, iterates through each page, reads its width and height,
// and writes the page number and dimensions to a CSV file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "pages_dimensions.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Wrap Document and StreamWriter in using blocks for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        using (StreamWriter csvWriter = new StreamWriter(outputCsvPath))
        {
            // Write CSV header
            csvWriter.WriteLine("PageNumber,Width,Height");

            // Pages are 1‑based in Aspose.Pdf
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];
                double width = page.PageInfo.Width;
                double height = page.PageInfo.Height;

                // Write page number and dimensions
                csvWriter.WriteLine($"{i},{width},{height}");
            }
        }

        Console.WriteLine($"Page dimensions written to '{outputCsvPath}'.");
    }
}