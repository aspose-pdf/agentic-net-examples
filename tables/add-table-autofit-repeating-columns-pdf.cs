// Add Table with AutoFit and Repeating Columns to PDF
//
// Loads an existing PDF, creates a table whose columns automatically fit the content and repeats
// the first two columns on each page, adds the table to the first page, and saves the modified
// document.
//
// Aspose.PDF for .NET 26.11.0 example (Tables), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure there is at least one page to add the table to
            Page page = doc.Pages[1];

            // Create a table and configure its layout
            Table table = new Table
            {
                ColumnAdjustment = ColumnAdjustment.AutoFitToContent,
                RepeatingColumnsCount = 2
            };

            // Example header row
            Row header = table.Rows.Add();
            header.Cells.Add("Header 1");
            header.Cells.Add("Header 2");

            // Example data row
            Row data = table.Rows.Add();
            data.Cells.Add("Data A");
            data.Cells.Add("Data B");

            // Add the table to the page's paragraph collection
            page.Paragraphs.Add(table);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}