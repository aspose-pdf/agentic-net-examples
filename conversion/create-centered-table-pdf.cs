// Create Table with Alignment and Borders in PDF
//
// Shows how to build a table, set horizontal alignment, borders, and cell padding using
// Aspose.Pdf's core Table API, add it to a page, and save the PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Text;
using Aspose.Pdf.Drawing; // for Color and BorderInfo

class Program
{
    static void Main()
    {
        const string outputPath = "table_output.pdf";

        // Create a new PDF document with a single blank page
        using (Document doc = new Document())
        {
            // Add an empty page (required for a PDF to be valid)
            Page page = doc.Pages.Add();

            // Build a table using the core Table API (not the tagged‑PDF API)
            Table table = new Table
            {
                // Center the table on the page
                HorizontalAlignment = HorizontalAlignment.Center,
                // Optional visual styling
                Border = new BorderInfo(BorderSide.All, 0.5f, Color.Black),
                DefaultCellBorder = new BorderInfo(BorderSide.All, 0.5f, Color.Gray),
                DefaultCellPadding = new MarginInfo(4, 4, 4, 4)
                // AlternativeText property does not exist in the core API – omitted
            };

            // ----- Table Header -----
            Row headerRow = table.Rows.Add();
            Cell th1 = headerRow.Cells.Add("Product");
            th1.Border = new BorderInfo(BorderSide.All, 1f, Color.Black);
            Cell th2 = headerRow.Cells.Add("Price");
            th2.Border = new BorderInfo(BorderSide.All, 1f, Color.Black);

            // ----- Table Body -----
            // First data row
            Row dataRow1 = table.Rows.Add();
            dataRow1.Cells.Add("Widget A");
            dataRow1.Cells.Add("$25.00");

            // Second data row
            Row dataRow2 = table.Rows.Add();
            dataRow2.Cells.Add("Widget B");
            dataRow2.Cells.Add("$40.00");

            // Add the table to the page's paragraph collection
            page.Paragraphs.Add(table);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with table saved to '{outputPath}'.");
    }
}
