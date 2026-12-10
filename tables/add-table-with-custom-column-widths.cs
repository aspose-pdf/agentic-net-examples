// Add Table with Custom Column Widths and Border to PDF
//
// Loads an existing PDF, creates a table with specified column widths and a 2‑point border, adds
// header and data rows, inserts the table into the first page, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Tables), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Get the first page (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[1];

            // Create a table with the required column widths and border width
            Table table = new Table
            {
                ColumnWidths = "60 120 180",                         // widths in points
                Border       = new BorderInfo(BorderSide.All, 2)    // 2‑point border on all sides
            };

            // Add a header row
            Row header = table.Rows.Add();
            header.Cells.Add("Header 1");
            header.Cells.Add("Header 2");
            header.Cells.Add("Header 3");

            // Add a sample data row
            Row data = table.Rows.Add();
            data.Cells.Add("Cell A");
            data.Cells.Add("Cell B");
            data.Cells.Add("Cell C");

            // Insert the table into the page's content
            page.Paragraphs.Add(table);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Table added and saved to '{outputPath}'.");
    }
}
