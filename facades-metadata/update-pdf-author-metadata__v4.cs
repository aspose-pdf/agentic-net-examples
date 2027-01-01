// Update PDF Author Metadata using PdfFileInfo
//
// Demonstrates how to load a PDF with PdfFileInfo, modify the Author metadata, and save the changes
// to a new file.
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
        const string outputPath = "UpdatedMetadata.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfFileInfo implements IDisposable, so wrap it in a using block.
        using (PdfFileInfo pdfInfo = new PdfFileInfo(inputPath))
        {
            // Set the Author metadata.
            pdfInfo.Author = "John Doe";

            // Save the updated PDF to a new file.
            pdfInfo.Save(outputPath);
        }

        Console.WriteLine($"Metadata updated and saved to '{outputPath}'.");
    }
}