// Export PDF Page Color Types to CSV
//
// Demonstrates opening a PDF with Aspose.Pdf, reading each page's ColorType property, and writing a
// CSV that maps page numbers to their colour types.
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
        const string outputCsv = "page_colors.csv";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Open the PDF and create the CSV writer inside using blocks for deterministic disposal
            using (Document doc = new Document(inputPath))
            using (StreamWriter writer = new StreamWriter(outputCsv, false))
            {
                // CSV header
                writer.WriteLine("PageNumber,ColorType");

                // Aspose.Pdf uses 1‑based page indexing
                for (int i = 1; i <= doc.Pages.Count; i++)
                {
                    Page page = doc.Pages[i];
                    // Convert the ColorType enum to its string representation
                    string colorType = page.ColorType.ToString();
                    writer.WriteLine($"{i},{colorType}");
                }
            }

            Console.WriteLine($"CSV file created: {outputCsv}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}