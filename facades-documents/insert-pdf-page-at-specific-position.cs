// Insert a Page into PDF at a Specific Position
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to insert the first page of a source PDF
// into a destination PDF at page number five, producing a new output file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePdf = "source.pdf";          // PDF containing the page to insert
        const string destinationPdf = "destination.pdf"; // PDF into which the page will be inserted
        const string outputPdf = "output.pdf";           // Resulting PDF after insertion
        const int insertAtPage = 5;                     // Insert position (page number is 1‑based)

        // Verify that the input files exist
        if (!File.Exists(sourcePdf))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePdf}");
            return;
        }
        if (!File.Exists(destinationPdf))
        {
            Console.Error.WriteLine($"Destination file not found: {destinationPdf}");
            return;
        }

        // PdfFileEditor does NOT implement IDisposable; do NOT wrap it in a using block
        var editor = new PdfFileEditor();

        try
        {
            // Insert the first page (page 1) of sourcePdf into destinationPdf at page 5
            // Correct overload: Insert(string targetFile, int insertLocation, string sourceFile, int startPage, int endPage, string outputFile)
            editor.Insert(destinationPdf, insertAtPage, sourcePdf, 1, 1, outputPdf);
            Console.WriteLine($"Page inserted successfully. Output saved to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}
