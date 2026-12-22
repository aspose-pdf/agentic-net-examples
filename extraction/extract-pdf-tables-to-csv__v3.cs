// Extract Table Locations to CSV
//
// Shows how to use Aspose.Pdf's TableAbsorber to locate tables in a PDF and write each table's page
// number, bounding rectangle coordinates, and row count to a CSV file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string csvPath   = "tables.csv";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Use TableAbsorber (core API) to locate tables on each page
            TableAbsorber absorber = new TableAbsorber();
            foreach (Page page in doc.Pages)
            {
                absorber.Visit(page);
            }

            // Create CSV file
            using (StreamWriter writer = new StreamWriter(csvPath))
            {
                // Header
                writer.WriteLine("PageNumber,LLX,LLY,URX,URY,RowCount");

                foreach (AbsorbedTable table in absorber.TableList)
                {
                    // Page number (1‑based) – AbsorbedTable provides it via PageNum
                    int pageNumber = table.PageNum;

                    // Rectangle coordinates of the table (coordinate box: llx, lly, urx, ury)
                    Aspose.Pdf.Rectangle rect = table.Rectangle;
                    string coordinates = $"{rect.LLX},{rect.LLY},{rect.URX},{rect.URY}";

                    // Row count – each AbsorbedTable contains a RowList collection
                    int rowCount = table.RowList.Count;

                    // Write CSV line
                    writer.WriteLine($"{pageNumber},{coordinates},{rowCount}");
                }
            }
        }

        Console.WriteLine($"CSV file created at '{csvPath}'.");
    }
}
