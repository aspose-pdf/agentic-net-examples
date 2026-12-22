// Save the rectangle coordinates of each extracted table to a CSV file named TableRectangles.csv.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // Required for TableAbsorber and AbsorbedTable

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string csvPath = "TableRectangles.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Open the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Prepare CSV file (overwrite if exists)
            using (StreamWriter csvWriter = new StreamWriter(csvPath, false))
            {
                // Write CSV header
                csvWriter.WriteLine("PageNumber,TableIndex,LLX,LLY,URX,URY");

                // Iterate pages using 1‑based indexing (Aspose.Pdf requirement)
                for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
                {
                    // Use TableAbsorber (core API) to find tables on the current page
                    TableAbsorber absorber = new TableAbsorber();
                    absorber.Visit(doc.Pages[pageNum]);

                    int tableIndex = 0;
                    foreach (AbsorbedTable absorbed in absorber.TableList)
                    {
                        // Page number is stored in AbsorbedTable.PageNum
                        int actualPage = absorbed.PageNum; // should equal pageNum
                        Aspose.Pdf.Rectangle rect = absorbed.Rectangle;

                        csvWriter.WriteLine($"{actualPage},{tableIndex},{rect.LLX},{rect.LLY},{rect.URX},{rect.URY}");
                        tableIndex++;
                    }
                }
            }
        }

        Console.WriteLine($"Table rectangles saved to '{csvPath}'.");
    }
}
