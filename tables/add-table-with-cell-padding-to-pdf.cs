// Add Table with Cell Padding to PDF
//
// Demonstrates loading an existing PDF, creating a table, setting a uniform cell padding of 5
// points using MarginInfo, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Tables), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure there is at least one page to add the table to
            Page page = doc.Pages[1];

            // Create a new table
            Table table = new Table();

            // Configure default cell padding to 5 points on all sides
            table.DefaultCellPadding = new MarginInfo(5, 5, 5, 5);

            // Optional: set column widths (in points)
            table.ColumnWidths = "200 200";

            // Add a header row
            Row header = table.Rows.Add();
            header.Cells.Add("Header 1");
            header.Cells.Add("Header 2");

            // Add a data row
            Row data = table.Rows.Add();
            data.Cells.Add("Cell A");
            data.Cells.Add("Cell B");

            // Insert the table into the page's paragraph collection
            page.Paragraphs.Add(table);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
