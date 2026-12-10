// Add Two Pages to PDF from MemoryStream
//
// Loads a PDF from a MemoryStream, adds two new pages, inserts a text fragment on each page, and
// saves the result as a new PDF file.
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
        const string inputPath = "Sample52.pdf";
        const string outputPath = "StreamTwoPages.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF from a memory stream
        byte[] pdfBytes = File.ReadAllBytes(inputPath);
        using (MemoryStream ms = new MemoryStream(pdfBytes))
        using (Document doc = new Document(ms))
        {
            // Add first new page and insert text
            doc.Pages.Add();
            Page firstPage = doc.Pages[doc.Pages.Count]; // 1‑based indexing
            firstPage.Paragraphs.Add(new TextFragment("First Stream"));

            // Add second new page and insert text
            doc.Pages.Add();
            Page secondPage = doc.Pages[doc.Pages.Count];
            secondPage.Paragraphs.Add(new TextFragment("Second Stream"));

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF with two new pages to '{outputPath}'.");
    }
}