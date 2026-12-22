// Extract Table Coordinates from PDF to CSV
//
// Opens a tagged PDF, uses TableAbsorber to locate tables on each page, retrieves their rectangle
// coordinates (LLX, LLY, URX, URY) and writes them along with the page index to a CSV file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "tables_coordinates.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Open the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Verify that the PDF contains a structure tree (tagged PDF). The TaggedContent property is null for non‑tagged PDFs.
            if (doc.TaggedContent == null)
            {
                Console.Error.WriteLine("The PDF is not a tagged PDF. Table structure information is unavailable.");
                return;
            }

            // Prepare CSV writer
            using (StreamWriter writer = new StreamWriter(outputCsvPath, false, Encoding.UTF8))
            {
                // CSV header
                writer.WriteLine("PageIndex,LLX,LLY,URX,URY");

                // Iterate through each page and absorb tables
                foreach (Page page in doc.Pages)
                {
                    TableAbsorber absorber = new TableAbsorber();
                    absorber.Visit(page);

                    foreach (AbsorbedTable table in absorber.TableList)
                    {
                        // The rectangle is expressed in points (LLX, LLY, URX, URY)
                        Aspose.Pdf.Rectangle rect = table.Rectangle;
                        int pageIndex = page.Number; // 1‑based page index

                        writer.WriteLine($"{pageIndex},{rect.LLX},{rect.LLY},{rect.URX},{rect.URY}");
                    }
                }
            }

            Console.WriteLine($"CSV file with table coordinates has been saved to '{outputCsvPath}'.");
        }
    }
}
