// Add Three Pages with Header, Body, and Footer to PDF
//
// Demonstrates opening an existing PDF, appending three new pages, inserting a text fragment on
// each page, and saving the modified document using Aspose.Pdf.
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
        const string inputPath  = "Sample55.pdf";
        const string outputPath = "SampleThreeSection.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the existing PDF
        using (Document doc = new Document(inputPath))
        {
            // Remember original page count (Aspose.Pdf uses 1‑based indexing)
            int originalCount = doc.Pages.Count;

            // Add three blank pages
            doc.Pages.Add();
            doc.Pages.Add();
            doc.Pages.Add();

            // Insert text on the newly added pages
            // First new page
            Page headerPage = doc.Pages[originalCount + 1];
            TextFragment header = new TextFragment("Header");
            headerPage.Paragraphs.Add(header);

            // Second new page
            Page bodyPage = doc.Pages[originalCount + 2];
            TextFragment body = new TextFragment("Body");
            bodyPage.Paragraphs.Add(body);

            // Third new page
            Page footerPage = doc.Pages[originalCount + 3];
            TextFragment footer = new TextFragment("Footer");
            footerPage.Paragraphs.Add(footer);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF as '{outputPath}'.");
    }
}