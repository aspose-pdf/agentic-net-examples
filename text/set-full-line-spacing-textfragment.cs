// Set Full Line Spacing for TextFragment in PDF
//
// Demonstrates loading a PDF, creating a TextFragment, configuring its line spacing to FullSize,
// adding it to a page, and saving the modified document.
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
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Create a TextFragment with the desired text
            TextFragment textFragment = new TextFragment("Sample text with full line spacing.");

            // Configure line spacing to FullSize
            textFragment.TextState.FormattingOptions = new TextFormattingOptions
            {
                LineSpacing = TextFormattingOptions.LineSpacingMode.FullSize
            };

            // Add the TextFragment directly to the first page's paragraphs collection
            Page page = doc.Pages[1];
            page.Paragraphs.Add(textFragment);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
