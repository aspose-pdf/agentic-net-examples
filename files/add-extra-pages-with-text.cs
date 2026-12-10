// Add Extra Pages with Text to PDF
//
// Shows how to load an existing PDF, add two new pages, place a TextFragment on each page, and save
// the modified document as a new file.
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
        const string inputPath = "Sample47.pdf";
        const string outputPath = "SampleTwoExtraTexts.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF document
        using (Document doc = new Document(inputPath))
        {
            // Add the first extra page and place a text fragment on it
            Page firstExtra = doc.Pages.Add();
            firstExtra.Paragraphs.Add(new TextFragment("First Extra"));

            // Add the second extra page and place a text fragment on it
            Page secondExtra = doc.Pages.Add();
            secondExtra.Paragraphs.Add(new TextFragment("Second Extra"));

            // Save the updated PDF to a new file
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF with extra pages to '{outputPath}'.");
    }
}