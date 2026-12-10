// Create a FloatingBox with Columns in a PDF
//
// Loads an existing PDF, adds a FloatingBox configured with two columns and custom spacing, inserts
// a long paragraph that flows across the columns, and saves the result.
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
        const string outputPath = "output_floatingbox.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the first page (1‑based indexing)
            Page page = doc.Pages[1];

            // Create a floating box with desired size
            // Width = 500, Height = 250 (adjust as needed)
            FloatingBox floatingBox = new FloatingBox(500, 250)
            {
                // Position the box on the page (left = 50, top = 500)
                Left = 50,
                Top = 500
            };

            // Configure columns for the floating box
            floatingBox.ColumnInfo.ColumnCount = 2;
            // ColumnSpacing expects a string value, so provide it as a string
            floatingBox.ColumnInfo.ColumnSpacing = "20";

            // Add a long paragraph that will flow across the columns
            TextFragment tf = new TextFragment(
                "Lorem ipsum dolor sit amet, consectetur adipiscing elit. " +
                "Sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. " +
                "Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris " +
                "nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in " +
                "reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur."
            );
            tf.TextState.FontSize = 12;
            floatingBox.Paragraphs.Add(tf);

            // Insert the floating box into the page
            page.Paragraphs.Add(floatingBox);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"FloatingBox PDF saved to '{outputPath}'.");
    }
}
