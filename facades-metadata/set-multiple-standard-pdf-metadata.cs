// Set Multiple Standard Metadata Fields in PDF
//
// Demonstrates how to load a PDF with PdfFileInfo, assign standard metadata properties such as
// Author, Title, and Creator, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "MultiStandardMeta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfFileInfo implements IDisposable, so wrap it in a using block.
        using (PdfFileInfo info = new PdfFileInfo(inputPath))
        {
            // Set standard metadata fields.
            info.Author  = "John Doe";
            info.Title   = "Sample Document with Multiple Metadata";
            info.Creator = "Aspose.Pdf.Facades Example";

            // Save the PDF with the updated metadata.
            info.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with updated metadata to '{outputPath}'.");
    }
}