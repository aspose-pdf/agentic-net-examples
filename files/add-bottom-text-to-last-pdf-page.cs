// Add Bottom Text to PDF's Last Page
//
// Demonstrates opening a PDF with Aspose.Pdf, locating the last page, creating a TextFragment
// positioned near the bottom left, adding it to the page, and saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Files), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "InputN.pdf";
        const string outputPath = "BottomInserted.pdf";
        const string text = "Bottom Text";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Get the last page (pages are 1‑based)
            int lastPageNumber = doc.Pages.Count;
            Page lastPage = doc.Pages[lastPageNumber];

            // Position the text near the bottom left of the page
            double leftMargin = 50;   // distance from the left edge
            double bottomMargin = 20; // distance from the bottom edge
            // In Aspose.Pdf the origin (0,0) is at the bottom‑left corner
            double yPos = bottomMargin;

            // Create a text fragment and set its position
            TextFragment tf = new TextFragment(text);
            tf.Position = new Position(leftMargin, yPos);

            // Add the fragment to the page
            lastPage.Paragraphs.Add(tf);

            // Save the modified document as PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved file with bottom text: {outputPath}");
    }
}