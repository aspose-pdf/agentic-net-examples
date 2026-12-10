// Retrieve PDF Page Count and Write to Metadata File
//
// Demonstrates how to open a PDF with Aspose.Pdf, obtain the total number of pages, and store the
// count in a simple metadata text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string metadataFile = "metadata.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }

        // PdfPageEditor does not expose a GetPages(string) overload.
        // The recommended way to obtain the total page count is to load the PDF
        // with the high‑level Document class and read Pages.Count.
        int totalPages;
        using (var doc = new Document(inputPdf))
        {
            totalPages = doc.Pages.Count;
        }

        // Write the page count to a metadata text file
        string metadata = $"TotalPages={totalPages}";
        File.WriteAllText(metadataFile, metadata);

        Console.WriteLine($"Total pages: {totalPages} (recorded in {metadataFile})");
    }
}
