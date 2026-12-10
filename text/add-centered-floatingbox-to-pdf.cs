// Add Centered FloatingBox to PDF Page
//
// Demonstrates loading a PDF, creating a FloatingBox with centered vertical and horizontal
// alignment, adding text to it, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // required for TextFragment and FloatingBox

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

        // Load the PDF document with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the first page (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[1];

            // Create a FloatingBox with explicit width and height
            // (FloatingBox does not have a constructor that accepts only text)
            FloatingBox floatingBox = new FloatingBox(200f, 100f);
            // Set alignments – use Center for vertical centering (Middle does not exist)
            floatingBox.VerticalAlignment   = VerticalAlignment.Center;
            floatingBox.HorizontalAlignment = HorizontalAlignment.Center;

            // Add the desired content to the box
            floatingBox.Paragraphs.Add(new TextFragment("Floating box content"));

            // Add the FloatingBox to the page
            page.Paragraphs.Add(floatingBox);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
