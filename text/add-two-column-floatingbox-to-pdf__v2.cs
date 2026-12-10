// Add Two-Column FloatingBox to PDF
//
// Demonstrates loading a PDF, creating a FloatingBox with two columns using ColumnInfo, adding it
// to the first page, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // optional, kept for completeness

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
            // Get the first page (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[1];

            // Create a FloatingBox and configure it to have two columns via ColumnInfo
            FloatingBox floatingBox = new FloatingBox
            {
                ColumnInfo = new ColumnInfo { ColumnCount = 2 }
                // Additional properties such as Width, Height, Position can be set here if needed
            };

            // Add the FloatingBox to the page's content
            page.Paragraphs.Add(floatingBox);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
