// Add TextFragments with Custom Line Spacing to PDF
//
// Demonstrates loading a PDF, inserting multiple TextFragment objects with default, relative, and
// absolute line spacing, and saving the updated document.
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure there is at least one page to work with
            Page page = doc.Pages[1];

            // 1. TextFragment with default line spacing
            TextFragment tf1 = new TextFragment("First line with default spacing.");
            page.Paragraphs.Add(tf1);

            // 2. TextFragment with relative line spacing (150% of the font size)
            TextFragment tf2 = new TextFragment("Second line with 1.5 line spacing.");
            tf2.TextState.LineSpacing = 1.5f; // relative line spacing
            page.Paragraphs.Add(tf2);

            // 3. TextFragment with absolute line spacing (20 points)
            TextFragment tf3 = new TextFragment("Third line with 20pt line spacing.");
            tf3.TextState.LineSpacing = 20f; // absolute line spacing in points
            page.Paragraphs.Add(tf3);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}