// Insert Text at Top of First PDF Page
//
// Shows how to open a PDF with Aspose.Pdf, add a text fragment near the top of the first page, and
// save the modified document.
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
        const string inputPath = "InputM.pdf";
        const string outputPath = "TopInserted.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least one page
            if (doc.Pages.Count == 0)
            {
                Console.Error.WriteLine("The PDF contains no pages.");
                return;
            }

            // Create a text fragment with the desired content
            TextFragment topText = new TextFragment("Top Text");
            // Position the text near the top-left corner of the page
            topText.Position = new Position(50, 800); // 50 points from left, 800 points from bottom
            topText.TextState.FontSize = 14; // optional: set font size

            // Add the text fragment to the first page (pages are 1‑based)
            Page firstPage = doc.Pages[1];
            firstPage.Paragraphs.Add(topText);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved as '{outputPath}'.");
    }
}