// Add Three Pages with Greek Text to PDF
//
// Demonstrates opening an existing PDF, adding three new pages, inserting the words "Alpha", "Beta"
// and "Gamma" as text fragments, and saving the result as a new file.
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
        const string inputPath  = "Sample19.pdf";
        const string outputPath = "SampleGreekThree.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Text values to add on the new pages
            string[] greekTexts = { "Alpha", "Beta", "Gamma" };

            foreach (string txt in greekTexts)
            {
                // Add a new blank page (pages are 1‑based, Add() returns the new page)
                Page newPage = doc.Pages.Add();

                // Create a text fragment with the desired string
                TextFragment fragment = new TextFragment(txt);
                // Optional styling
                fragment.TextState.FontSize = 24;
                fragment.TextState.ForegroundColor = Aspose.Pdf.Color.Black;

                // Add the text fragment to the page's paragraph collection
                newPage.Paragraphs.Add(fragment);
            }

            // Save the modified document as a new PDF file
            doc.Save(outputPath);
        }

        Console.WriteLine($"Created '{outputPath}' with three additional pages.");
    }
}