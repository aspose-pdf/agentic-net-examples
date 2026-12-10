// Set PDF Creator Metadata Using PdfFileInfo
//
// Demonstrates how to load a PDF with PdfFileInfo, change the Creator metadata property, and save
// the updated document to a new file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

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
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF file information, modify the Creator, and save the updated PDF.
        using (PdfFileInfo pdfInfo = new PdfFileInfo(inputPath))
        {
            // Assign a new Creator value.
            pdfInfo.Creator = "Acme Corp";

            // Save the PDF with the updated information.
            pdfInfo.SaveNewInfo(outputPath);
        }

        Console.WriteLine($"Creator set and saved to '{outputPath}'.");
    }
}