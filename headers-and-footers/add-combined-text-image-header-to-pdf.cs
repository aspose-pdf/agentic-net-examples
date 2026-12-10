// Add Combined Text and Image Header to PDF
//
// Demonstrates how to create a header that contains both text and an image using a table, apply it
// to every page of a PDF, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Headers and footers), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string headerImagePath = "header.png";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(headerImagePath))
        {
            Console.Error.WriteLine($"Header image not found: {headerImagePath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPdfPath))
        {
            // Create a header/footer container.
            HeaderFooter header = new HeaderFooter();

            // Build a table with two columns: text on the left, image on the right.
            Table table = new Table
            {
                ColumnWidths = "50% 50%"
            };

            // Add a single row to the table.
            Row row = table.Rows.Add();

            // First cell: add a text fragment.
            Cell textCell = row.Cells.Add();
            TextFragment txt = new TextFragment("Document Header");
            txt.TextState.FontSize = 12;
            txt.TextState.FontStyle = FontStyles.Bold;
            txt.TextState.ForegroundColor = Aspose.Pdf.Color.Black;
            textCell.Paragraphs.Add(txt);

            // Second cell: add an image.
            Cell imageCell = row.Cells.Add();
            // Use the core Image class; set FixWidth/FixHeight if scaling is required.
            Image img = new Image
            {
                File = headerImagePath,
                // Example scaling – adjust as needed.
                FixWidth = 30,
                FixHeight = 30,
                HorizontalAlignment = HorizontalAlignment.Center
            };
            imageCell.Paragraphs.Add(img);

            // Attach the table to the header via the Paragraphs collection.
            header.Paragraphs.Add(table);

            // Apply the header to every page.
            foreach (Page page in doc.Pages)
            {
                page.Header = header;
            }

            // Save the modified PDF.
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF saved with combined header to '{outputPdfPath}'.");
    }
}
