// Add Header and Footer Pages to PDF
//
// Demonstrates opening an existing PDF, adding two new pages, inserting a "Header" and a "Footer"
// text fragment on each page, and saving the result.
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
        const string inputPath  = "Sample18.pdf";
        const string outputPath = "SampleHeaderFooterTwoPages.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add a new page at the end and place the header text
            Page headerPage = doc.Pages.Add();
            TextFragment headerFragment = new TextFragment("Header");
            headerPage.Paragraphs.Add(headerFragment);

            // Add another new page and place the footer text
            Page footerPage = doc.Pages.Add();
            TextFragment footerFragment = new TextFragment("Footer");
            footerPage.Paragraphs.Add(footerFragment);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved as '{outputPath}'.");
    }
}