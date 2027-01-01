// Set PDF Creator Metadata using PdfFileInfo
//
// Demonstrates loading a PDF with PdfFileInfo, assigning the Creator metadata property, and saving
// the updated document to a new file.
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
        const string outputPath = "CreatorSet.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfFileInfo implements IDisposable, so wrap it in a using block.
        using (PdfFileInfo pdfInfo = new PdfFileInfo(inputPath))
        {
            // Assign the Creator metadata.
            pdfInfo.Creator = "Acme Corp";

            // Save the PDF with the updated metadata.
            pdfInfo.SaveNewInfo(outputPath);
        }

        Console.WriteLine($"Creator metadata set and saved to '{outputPath}'.");
    }
}