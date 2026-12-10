// Get PDF Page Count After Processing Paragraphs
//
// Loads a PDF, forces paragraph layout calculations with ProcessParagraphs, retrieves the total
// page count, and writes the count to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCountPath = "pagecount.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure all paragraph layout calculations are performed
            doc.ProcessParagraphs();

            // Retrieve the total number of pages (Pages.Count is 1‑based)
            int pageCount = doc.Pages.Count;

            // Write the page count to a text file
            File.WriteAllText(outputCountPath, pageCount.ToString());

            Console.WriteLine($"Page count ({pageCount}) written to '{outputCountPath}'.");
        }
    }
}