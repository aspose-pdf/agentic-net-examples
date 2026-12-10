// Add Three Pages with Text to PDF
//
// Demonstrates loading an existing PDF, appending three new blank pages, inserting a text fragment
// on each page, and saving the result as a new PDF file.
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
        const string inputPath  = "InputQ.pdf";
        const string outputPath = "GreekPages.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Text to add on each new page
            string[] pageTexts = { "Alpha", "Beta", "Gamma" };

            foreach (string txt in pageTexts)
            {
                // Add a new blank page at the end of the document
                Page newPage = doc.Pages.Add();

                // Create a text fragment with the desired content
                TextFragment fragment = new TextFragment(txt);

                // Add the text fragment to the page's paragraph collection
                newPage.Paragraphs.Add(fragment);
            }

            // Save the modified document to the specified output file
            doc.Save(outputPath);
        }

        Console.WriteLine($"GreekPages.pdf created successfully.");
    }
}