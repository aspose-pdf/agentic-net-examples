// Set Standard PDF Metadata Using PdfFileInfo
//
// Demonstrates how to load a PDF with PdfFileInfo, assign standard metadata fields (Author, Title,
// Keywords, Creator), and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "CompleteStandardMetadata.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfFileInfo implements IDisposable – wrap it in a using block for deterministic cleanup
        using (PdfFileInfo info = new PdfFileInfo(inputPath))
        {
            // Set standard metadata properties
            info.Author   = "John Doe";
            info.Title    = "Sample Document with Complete Metadata";
            info.Keywords = "Aspose.Pdf, Metadata, Example";
            info.Creator  = "My Application";

            // Save the PDF with the updated metadata
            info.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with updated metadata to '{outputPath}'.");
    }
}