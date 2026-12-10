// Load PDF and Verify Page Count
//
// Shows how to load a PDF file with Aspose.Pdf and confirm successful loading by reading the
// document's page count.
//
// Aspose.PDF for .NET 26.11.0 example (Facades secure documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document using the cross‑platform Document class.
            using (var pdfDoc = new Document(inputPath))
            {
                // Verify successful loading by checking the page count.
                int pageCount = pdfDoc.Pages.Count;
                Console.WriteLine($"PDF loaded successfully. Page count: {pageCount}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load PDF: {ex.Message}");
        }
    }
}
