// Create a Centered FloatingBox with a Two-Column Table in PDF
//
// Loads an existing PDF, adds a centered FloatingBox containing a two‑column table, and saves the
// updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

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
            // Access the first page (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[1];

            // Create a FloatingBox and configure its basic properties
            FloatingBox box = new FloatingBox
            {
                HorizontalAlignment = HorizontalAlignment.Center, // align horizontally on the page
                Width = 300,
                Height = 150,
                Border = new BorderInfo(BorderSide.All, 1),
                BackgroundColor = Aspose.Pdf.Color.LightGray
            };

            // Build a 2‑column layout inside the FloatingBox using a Table
            Table table = new Table
            {
                // Two equal columns (150 + 150 = box.Width)
                ColumnWidths = "150 150",
                Border = new BorderInfo(BorderSide.All, 1)
            };

            // First row – two cells with sample text
            Row row = table.Rows.Add();
            Cell cell1 = row.Cells.Add();
            cell1.Paragraphs.Add(new TextFragment("Column 1"));
            Cell cell2 = row.Cells.Add();
            cell2.Paragraphs.Add(new TextFragment("Column 2"));

            // Add the table to the FloatingBox
            box.Paragraphs.Add(table);

            // Add the FloatingBox to the page's paragraph collection
            page.Paragraphs.Add(box);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
