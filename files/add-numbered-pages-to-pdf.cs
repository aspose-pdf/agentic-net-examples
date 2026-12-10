// Add Numbered Pages to PDF
//
// Demonstrates opening an existing PDF, adding three blank pages, inserting the texts "One", "Two",
// and "Three" on each new page, and saving the result as a new PDF file using Aspose.Pdf.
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
        const string inputPath  = "Sample13.pdf";
        const string outputPath = "SampleNumbers.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Text values to add on the new pages
            string[] pageTexts = { "One", "Two", "Three" };

            foreach (string txt in pageTexts)
            {
                // Add a new blank page at the end of the document
                Page newPage = doc.Pages.Add();

                // Create a TextFragment with the desired text
                TextFragment tf = new TextFragment(txt);

                // Optionally set font size or other properties
                tf.TextState.FontSize = 48;

                // Add the text fragment to the page's paragraph collection
                newPage.Paragraphs.Add(tf);
            }

            // Save the modified document as a PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Created '{outputPath}' with three numbered pages.");
    }
}