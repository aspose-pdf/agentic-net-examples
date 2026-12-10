// Set Column Widths for a FloatingBox in a PDF
//
// Demonstrates loading a PDF, creating a FloatingBox, defining column widths via
// ColumnInfo.ColumnWidths, adding a text fragment, and saving the modified document.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure there is at least one page to work with
            if (doc.Pages.Count == 0)
            {
                Console.Error.WriteLine("The document has no pages.");
                return;
            }

            // Get the first page (1‑based indexing)
            Page page = doc.Pages[1];

            // Create a FloatingBox and configure its column widths
            FloatingBox floatingBox = new FloatingBox();

            // ColumnInfo holds layout information for the FloatingBox
            ColumnInfo colInfo = new ColumnInfo
            {
                // Define three columns with specific widths (in points)
                // ColumnWidths expects a space‑separated string, not a double array
                ColumnWidths = "100 200 100"
            };
            floatingBox.ColumnInfo = colInfo;

            // Optionally add some content to the FloatingBox (e.g., a paragraph)
            floatingBox.Paragraphs.Add(new TextFragment("Sample text inside FloatingBox."));

            // Add the configured FloatingBox to the page's paragraph collection
            page.Paragraphs.Add(floatingBox);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
