// Convert Text File to PDF
//
// Loads a plain‑text file, creates a TextFragment, adds it to a new PDF page, and saves the
// document as a PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.txt";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the plain‑text file content
        string text = File.ReadAllText(inputPath);

        // Create a new PDF document and ensure deterministic disposal
        using (Document doc = new Document())
        {
            // Add a new page to the document
            Page page = doc.Pages.Add();

            // Create a TextFragment from the loaded text
            TextFragment fragment = new TextFragment(text);

            // Add the fragment to the page's paragraph collection
            page.Paragraphs.Add(fragment);

            // Save the document as PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}