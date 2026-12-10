// Add Page Numbers to All PDF Pages
//
// Demonstrates how to bind a PDF with PdfFileStamp, add sequential page numbers to every page using
// default formatting, and save the stamped document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "numberedAll.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Determine total number of pages
        int pageCount;
        using (Document doc = new Document(inputPath))
        {
            pageCount = doc.Pages.Count;
        }

        // Create a PdfFileStamp, bind the target PDF, add page numbers, and save
        using (PdfFileStamp stamp = new PdfFileStamp())
        {
            stamp.BindPdf(inputPath);

            // Default formatted text for page numbers
            FormattedText formattedText = new FormattedText("Page #");

            // Add page numbers to all pages (from 1 to pageCount)
            stamp.AddPageNumber(formattedText, 1, pageCount);

            // Save the stamped PDF
            stamp.Save(outputPath);
        }

        Console.WriteLine($"Numbered PDF saved to '{outputPath}'.");
    }
}