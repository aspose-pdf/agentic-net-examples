// Add Custom Metadata to PDF using PdfFileInfo
//
// Demonstrates how to load a PDF, add custom metadata entries with PdfFileInfo, and save the
// updated document.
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
        const string outputPath = "UpdatedCustom.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF file information (metadata) using PdfFileInfo
        PdfFileInfo pdfInfo = new PdfFileInfo(inputPath);

        // Add custom metadata entries
        pdfInfo.SetMetaInfo("Dept", "HR");
        pdfInfo.SetMetaInfo("Confidential", "Yes");

        // Save the PDF with the updated metadata to a new file
        pdfInfo.Save(outputPath);

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}