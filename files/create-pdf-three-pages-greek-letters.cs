// Create PDF with Three Pages and Add Greek Letters
//
// The example creates a new PDF document, adds three pages, places the words "Alpha", "Beta", and
// "Gamma" on each page, and saves the file as GreekLetters.pdf.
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
        const string outputPath = "GreekLetters.pdf";

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // The document starts with one page; add two more to have three pages total
            doc.Pages.Add(); // Page 2
            doc.Pages.Add(); // Page 3

            // Text to place on each page
            string[] texts = { "Alpha", "Beta", "Gamma" };

            // Iterate over pages using 1‑based indexing
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                // Create a text fragment for the current page
                TextFragment tf = new TextFragment(texts[i - 1])
                {
                    // Set visual appearance (optional)
                    TextState = { FontSize = 48, ForegroundColor = Aspose.Pdf.Color.Black }
                };

                // Add the fragment to the page's paragraph collection
                doc.Pages[i].Paragraphs.Add(tf);
            }

            // Save the PDF file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}