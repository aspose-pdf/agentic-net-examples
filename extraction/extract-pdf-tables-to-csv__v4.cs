// Extract PDF table cell data with TableAbsorber and save one CSV file per table.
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
        const string outputFolder = "ExtractedTables";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load PDF inside a using block for deterministic disposal
            using (Document pdfDoc = new Document(inputPdfPath))
            {
                // TableAbsorber extracts tables from the document
                TableAbsorber absorber = new TableAbsorber();

                // Visit each page individually – this populates absorber.TableList
                foreach (Page page in pdfDoc.Pages)
                {
                    absorber.Visit(page);
                }

                if (absorber.TableList.Count == 0)
                {
                    Console.WriteLine("No tables were found in the PDF.");
                    return;
                }

                int tableIndex = 1;
                foreach (AbsorbedTable table in absorber.TableList)
                {
                    string csvPath = Path.Combine(outputFolder, $"Table_{tableIndex}.csv");

                    using (StreamWriter writer = new StreamWriter(csvPath, false, Encoding.UTF8))
                    {
                        // Iterate rows of the absorbed table
                        foreach (AbsorbedRow row in table.RowList)
                        {
                            var cellTexts = new string[row.CellList.Count];
                            for (int i = 0; i < row.CellList.Count; i++)
                            {
                                var cell = row.CellList[i];
                                // Concatenate all text fragments inside the cell
                                var sb = new StringBuilder();
                                foreach (TextFragment frag in cell.TextFragments)
                                {
                                    sb.Append(frag.Text);
                                }
                                string cellText = sb.ToString();
                                // Escape double quotes for CSV
                                cellText = cellText?.Replace("\"", "\"\"") ?? string.Empty;
                                cellTexts[i] = $"\"{cellText}\"";
                            }
                            // Write the CSV line
                            writer.WriteLine(string.Join(",", cellTexts));
                        }
                    }

                    Console.WriteLine($"Table {tableIndex} saved to '{csvPath}'.");
                    tableIndex++;
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing PDF: {ex.Message}");
        }
    }
}
