// Add Table to PDF Footnote
//
// Demonstrates loading a PDF, creating a footnote, inserting a table into the footnote, and saving
// the modified document using Aspose.Pdf for .NET.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // Added to resolve TextFragment type

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least one page
            Page page = doc.Pages[1];

            // Create a text fragment that will hold the footnote
            TextFragment body = new TextFragment("Sample body text");

            // Create a footnote (Note) and add a table to its Paragraphs collection
            Note footnote = new Note();
            footnote.Text = "Footnote contents"; // optional plain text

            // Build a simple table (2 columns, 1 row)
            Table table = new Table { ColumnWidths = "200 200" };
            Row row = table.Rows.Add();
            row.Cells.Add("Cell 1");
            row.Cells.Add("Cell 2");

            // Add the table to the footnote
            footnote.Paragraphs.Add(table);

            // Attach the footnote to the text fragment
            body.FootNote = footnote;

            // Add the text fragment (with its footnote) to the page
            page.Paragraphs.Add(body);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF with footnote table to '{outputPath}'.");
    }
}
