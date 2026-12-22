// Extract tables and generate a CSV file that includes a column indicating the source page number
// for each row.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class PdfTableToCsv
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "tables.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Open the PDF document inside a using block for deterministic disposal.
        using (Document pdfDoc = new Document(inputPdfPath))
        using (StreamWriter csvWriter = new StreamWriter(outputCsvPath, false, Encoding.UTF8))
        {
            // Write a simple header. The exact number of columns is unknown at compile time,
            // so we provide a placeholder that can be edited later if needed.
            csvWriter.WriteLine("PageNumber,Column1,Column2,Column3,...");

            // Pages are 1‑based in Aspose.Pdf.
            for (int pageIndex = 1; pageIndex <= pdfDoc.Pages.Count; pageIndex++)
            {
                Page page = pdfDoc.Pages[pageIndex];

                // TableAbsorber extracts tables from the current page.
                TableAbsorber absorber = new TableAbsorber();
                absorber.Visit(page);

                // Iterate over each detected (absorbed) table.
                foreach (AbsorbedTable absorbedTable in absorber.TableList)
                {
                    // Iterate over rows of the absorbed table.
                    foreach (AbsorbedRow absorbedRow in absorbedTable.RowList)
                    {
                        StringBuilder lineBuilder = new StringBuilder();
                        // Start the CSV line with the source page number.
                        lineBuilder.Append(pageIndex);

                        // Iterate over cells of the row.
                        foreach (AbsorbedCell absorbedCell in absorbedRow.CellList)
                        {
                            // Concatenate all text fragments inside the cell.
                            string cellText = string.Empty;
                            if (absorbedCell.TextFragments != null && absorbedCell.TextFragments.Count > 0)
                            {
                                StringBuilder cellBuilder = new StringBuilder();
                                foreach (TextFragment tf in absorbedCell.TextFragments)
                                {
                                    cellBuilder.Append(tf.Text);
                                }
                                cellText = cellBuilder.ToString();
                            }

                            // Escape double quotes.
                            if (cellText.Contains("\""))
                                cellText = cellText.Replace("\"", "\"\"");

                            // Quote the field if it contains a comma, quote, or newline.
                            bool mustQuote = cellText.Contains(",") || cellText.Contains("\"") || cellText.Contains("\n") || cellText.Contains("\r");
                            if (mustQuote)
                                cellText = $"\"{cellText}\"";

                            lineBuilder.Append(',').Append(cellText);
                        }

                        csvWriter.WriteLine(lineBuilder.ToString());
                    }
                }
            }
        }

        Console.WriteLine($"Table data extracted to CSV: {outputCsvPath}");
    }
}
