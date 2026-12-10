// Add Pages with Text to Existing PDF
//
// Loads an existing PDF, adds three new blank pages, inserts the strings "Alpha", "Beta", and
// "Gamma" as text fragments on each page, and saves the result as a new PDF.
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
        const string inputPath  = "Sample5.pdf";
        const string outputPath = "SampleGreek.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add three new pages and insert the required text on each
            string[] texts = { "Alpha", "Beta", "Gamma" };

            foreach (string txt in texts)
            {
                // Add a new blank page; Pages.Add() returns the created Page
                Page newPage = doc.Pages.Add();

                // Create a text fragment with the desired string
                TextFragment tf = new TextFragment(txt);

                // Optional: set text color (cross‑platform Aspose.Pdf.Color)
                tf.TextState.ForegroundColor = Aspose.Pdf.Color.Black;

                // Add the text fragment to the page's paragraph collection
                newPage.Paragraphs.Add(tf);
            }

            // Save the modified document as the new file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved as '{outputPath}'.");
    }
}