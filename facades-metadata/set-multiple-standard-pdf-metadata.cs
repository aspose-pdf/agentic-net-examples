// Set Multiple Standard PDF Metadata Fields
//
// Demonstrates how to load a PDF with PdfFileInfo, assign standard metadata properties such as
// Author, Title, and Creator, and save the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "MultiStandardMeta.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load PDF metadata using PdfFileInfo (implements IDisposable)
            using (PdfFileInfo pdfInfo = new PdfFileInfo(inputPath))
            {
                // Set standard metadata fields
                pdfInfo.Author = "John Doe";
                pdfInfo.Title = "Sample Document with Metadata";
                pdfInfo.Creator = "My Application";

                // Save the PDF with the updated metadata
                pdfInfo.Save(outputPath);
            }

            Console.WriteLine($"PDF saved with metadata to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}