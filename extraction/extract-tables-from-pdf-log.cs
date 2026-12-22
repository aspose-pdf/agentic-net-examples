// Extract Tables from PDF and Log Results
//
// Demonstrates how to use Aspose.Pdf's TableAbsorber to detect tables on each page of a PDF and
// write a summary log with page numbers, table counts, and dimensions.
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
        const string logPath   = "ExtractionLog.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                int totalTables = 0;

                using (StreamWriter writer = new StreamWriter(logPath, false))
                {
                    writer.WriteLine($"Processing document: {Path.GetFileName(inputPath)}");
                    writer.WriteLine($"Total pages: {doc.Pages.Count}");
                    writer.WriteLine();

                    // Pages are 1‑based in Aspose.Pdf
                    for (int i = 1; i <= doc.Pages.Count; i++)
                    {
                        // Use TableAbsorber correctly – call Visit on the page
                        TableAbsorber tableAbsorber = new TableAbsorber();
                        tableAbsorber.Visit(doc.Pages[i]);

                        int pageTableCount = tableAbsorber.TableList.Count;
                        totalTables += pageTableCount;

                        writer.WriteLine($"Page {i}: {pageTableCount} table(s) found.");

                        // Write basic table dimensions (rows x columns)
                        for (int t = 0; t < pageTableCount; t++)
                        {
                            var absorbedTable = tableAbsorber.TableList[t];
                            int rowCount = absorbedTable.RowList.Count;
                            int columnCount = 0;
                            if (rowCount > 0)
                            {
                                // Assuming a regular table – take cell count from the first row
                                columnCount = absorbedTable.RowList[0].CellList.Count;
                            }
                            writer.WriteLine($"  Table {t + 1}: Rows={rowCount}, Columns={columnCount}");
                        }
                    }

                    writer.WriteLine();
                    writer.WriteLine($"Total tables in document: {totalTables}");
                }

                Console.WriteLine($"Extraction log written to '{logPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
