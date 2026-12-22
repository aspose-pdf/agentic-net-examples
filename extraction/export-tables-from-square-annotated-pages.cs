// Export Tables from Pages with Square Annotations to CSV
//
// The example loads a PDF, finds pages that contain a SquareAnnotation, extracts any tables on
// those pages using TableAbsorber, and writes the table data to a CSV file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputCsv = "AnnotatedPagesTables.csv";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // StringBuilder to accumulate CSV data from all tables
        StringBuilder csvBuilder = new StringBuilder();

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Iterate pages using 1‑based indexing (Aspose.Pdf requirement)
            for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
            {
                Page page = doc.Pages[pageNum];

                // Check if the page contains at least one SquareAnnotation
                bool hasSquare = false;
                foreach (Annotation annot in page.Annotations)
                {
                    if (annot is SquareAnnotation)
                    {
                        hasSquare = true;
                        break;
                    }
                }

                if (!hasSquare)
                    continue; // Skip pages without SquareAnnotation

                // Use TableAbsorber (core API) to find tables on the page
                TableAbsorber absorber = new TableAbsorber();
                absorber.Visit(page);

                int tableIndex = 1;
                foreach (AbsorbedTable absorbedTable in absorber.TableList)
                {
                    csvBuilder.AppendLine($"# Page {pageNum}, Table {tableIndex}");

                    // Iterate rows and cells to build CSV lines
                    foreach (AbsorbedRow row in absorbedTable.RowList)
                    {
                        List<string> cellTexts = new List<string>();
                        foreach (AbsorbedCell cell in row.CellList)
                        {
                            // Concatenate all text fragments inside the cell
                            StringBuilder cellBuilder = new StringBuilder();
                            foreach (TextFragment fragment in cell.TextFragments)
                            {
                                cellBuilder.Append(fragment.Text);
                            }
                            // Escape double quotes and commas for CSV compliance
                            string cellText = cellBuilder.ToString();
                            if (cellText.Contains('"') || cellText.Contains(','))
                            {
                                cellText = '"' + cellText.Replace("\"", "\"\"") + '"';
                            }
                            cellTexts.Add(cellText);
                        }
                        csvBuilder.AppendLine(string.Join(",", cellTexts));
                    }

                    csvBuilder.AppendLine(); // Separate tables
                    tableIndex++;
                }
            }
        }

        // Write the accumulated CSV data to the target file
        File.WriteAllText(outputCsv, csvBuilder.ToString(), Encoding.UTF8);
        Console.WriteLine($"Export completed: {outputCsv}");
    }
}
