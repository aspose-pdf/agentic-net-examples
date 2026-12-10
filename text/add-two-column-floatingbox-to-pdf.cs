// Add a Two-Column FloatingBox to a PDF
//
// The example loads an existing PDF, creates a FloatingBox containing a two‑column table with
// custom column widths, adds text to each cell, and saves the modified document.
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

            // Create a FloatingBox.  The FloatingBox itself does not expose column width
            // properties in the version used, so we embed a Table inside the box and set the
            // column widths on the Table.
            FloatingBox box = new FloatingBox
            {
                // Optional visual styling for the box itself
                BackgroundColor = Aspose.Pdf.Color.LightGray,
                Border = new BorderInfo(BorderSide.All, 1f),
                // Space between the box and surrounding content
                Margin = new MarginInfo { Top = 10, Bottom = 10, Left = 10, Right = 10 }
            };

            // Build a two‑column table with custom widths
            Table table = new Table
            {
                // Widths are expressed in points (1/72 inch) as a space‑separated string
                ColumnWidths = "150 250",
                // Give the table a thin border for visual clarity
                DefaultCellBorder = new BorderInfo(BorderSide.All, 0.5f)
            };

            // First row – add the two cells with the desired text
            Row row = table.Rows.Add();
            // Cell 0 – first column
            Cell cell1 = row.Cells.Add();
            TextFragment tf1 = new TextFragment("This is the first column.");
            tf1.TextState.FontSize = 12;
            cell1.Paragraphs.Add(tf1);

            // Cell 1 – second column (longer text to demonstrate wrapping)
            Cell cell2 = row.Cells.Add();
            TextFragment tf2 = new TextFragment("This is the second column with a longer text to demonstrate wrapping.");
            tf2.TextState.FontSize = 12;
            cell2.Paragraphs.Add(tf2);

            // Add the table to the floating box
            box.Paragraphs.Add(table);

            // Insert the FloatingBox into the page
            page.Paragraphs.Add(box);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
