// Add Pages and Text to Existing PDF
//
// Shows how to open an existing PDF, add two new pages, insert a text fragment on each new page,
// and save the updated document as a new file.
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
        const string inputPath = "Sample30.pdf";
        const string outputPath = "SampleTwoUpdates.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // ---- Add first new page and insert text ----
            Page firstNewPage = doc.Pages.Add();                     // Adds a page at the end (1‑based indexing)
            TextFragment firstFragment = new TextFragment("First Update");
            firstNewPage.Paragraphs.Add(firstFragment);             // Add the text to the page

            // ---- Add second new page and insert text ----
            Page secondNewPage = doc.Pages.Add();
            TextFragment secondFragment = new TextFragment("Second Update");
            secondNewPage.Paragraphs.Add(secondFragment);

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved as '{outputPath}'.");
    }
}