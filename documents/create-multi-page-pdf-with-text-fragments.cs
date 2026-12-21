// Create Multi-Page PDF and Add Text to Each Page
//
// Demonstrates how to create a PDF document, add multiple pages, place a TextFragment on each page,
// and save the result as a multi‑page PDF file.
//
// Aspose.PDF for .NET 26.12.0 example (Documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        // Output file path (can be adjusted as needed)
        string outputPath = "MultiPage.pdf";

        // Create a new PDF document. A freshly instantiated Document does NOT contain any pages,
        // so we must add the pages explicitly before accessing them.
        using (Document doc = new Document())
        {
            // ---- Page 1 -------------------------------------------------------
            Page page1 = doc.Pages.Add();               // Add first blank page
            TextFragment tf1 = new TextFragment("This is the first page.");
            page1.Paragraphs.Add(tf1);                  // Add text to page 1

            // ---- Page 2 -------------------------------------------------------
            Page page2 = doc.Pages.Add();               // Add second blank page
            TextFragment tf2 = new TextFragment("This is the second page.");
            page2.Paragraphs.Add(tf2);                  // Add text to page 2

            // Save the multi‑page PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{Path.GetFullPath(outputPath)}'");
    }
}
