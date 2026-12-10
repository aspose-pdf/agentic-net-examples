// Extract PDF Page MediaBox Dimensions to CSV
//
// Loads a PDF, iterates through each page, reads the MediaBox width and height, and writes the page
// number with those dimensions to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "pages_info.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Open the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        // Open the CSV file for writing inside a using block
        using (StreamWriter csvWriter = new StreamWriter(outputCsvPath, false, System.Text.Encoding.UTF8))
        {
            // Write CSV header
            csvWriter.WriteLine("PageNumber,MediaBoxWidth,MediaBoxHeight");

            // Pages are 1‑based in Aspose.Pdf
            for (int i = 1; i <= pdfDoc.Pages.Count; i++)
            {
                Page page = pdfDoc.Pages[i];

                // MediaBox is an Aspose.Pdf.Rectangle
                Aspose.Pdf.Rectangle mediaBox = page.MediaBox;

                // Width = URX - LLX, Height = URY - LLY
                double width  = mediaBox.URX - mediaBox.LLX;
                double height = mediaBox.URY - mediaBox.LLY;

                // Write the data as a CSV line
                csvWriter.WriteLine($"{i},{width},{height}");
            }
        }

        Console.WriteLine($"Page information written to '{outputCsvPath}'.");
    }
}