// Merge Two PDFs with Aspose.Pdf
//
// Demonstrates loading two PDF files, appending the pages of the second document to the first using
// Document.Pages.Add, and saving the merged result.
//
// Aspose.PDF for .NET 26.11.0 example (Merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Paths to the input PDF files
        const string firstPdfPath  = "first.pdf";
        const string secondPdfPath = "second.pdf";
        const string outputPdfPath = "merged.pdf";

        // Verify that both source files exist
        if (!File.Exists(firstPdfPath))
        {
            Console.Error.WriteLine($"File not found: {firstPdfPath}");
            return;
        }
        if (!File.Exists(secondPdfPath))
        {
            Console.Error.WriteLine($"File not found: {secondPdfPath}");
            return;
        }

        // Load both PDFs inside nested using blocks to ensure proper disposal
        using (Document target = new Document(firstPdfPath))
        using (Document source = new Document(secondPdfPath))
        {
            // Append all pages from the source document to the target document
            target.Pages.Add(source.Pages);

            // Save the merged document
            target.Save(outputPdfPath);
        }

        Console.WriteLine($"Merged PDF saved to '{outputPdfPath}'.");
    }
}