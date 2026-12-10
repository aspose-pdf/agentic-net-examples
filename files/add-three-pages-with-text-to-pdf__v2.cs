// Add Three Pages with Text to Existing PDF
//
// Demonstrates loading an existing PDF, appending three blank pages, inserting the words "One",
// "Two", "Three" on each page, and saving the result as a new PDF file.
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
        const string inputPath  = "Sample44.pdf";
        const string outputPath = "Sample123.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add three new pages and insert the required text on each
            for (int i = 1; i <= 3; i++)
            {
                // Append a new blank page at the end of the document
                Page newPage = doc.Pages.Add();

                // Determine the text to place on this page
                string pageText = i == 1 ? "One" :
                                  i == 2 ? "Two" :
                                           "Three";

                // Create a TextFragment with the desired content
                TextFragment fragment = new TextFragment(pageText);

                // Add the text fragment to the page's paragraph collection
                newPage.Paragraphs.Add(fragment);
            }

            // Save the modified document to the new file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved as '{outputPath}'.");
    }
}