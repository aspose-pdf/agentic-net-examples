// Get PDF Page Count and Save to Text File
//
// Demonstrates loading a PDF with Aspose.Pdf, retrieving the total number of pages, and writing the
// count to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "pagecount.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Load the PDF document; using ensures proper disposal
        using (Document doc = new Document(pdfPath))
        {
            // Get total number of pages (Pages.Count is 1‑based)
            int pageCount = doc.Pages.Count;

            // Write the page count to a text file
            File.WriteAllText(outputPath, pageCount.ToString());

            Console.WriteLine($"Page count ({pageCount}) written to {outputPath}");
        }
    }
}