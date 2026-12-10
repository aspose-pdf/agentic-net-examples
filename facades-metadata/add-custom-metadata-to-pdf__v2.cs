// Add Custom Metadata to PDF using PdfFileInfo
//
// Demonstrates loading a PDF with PdfFileInfo, adding a custom metadata entry, and saving the
// updated document.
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
        const string outputPath = "CustomMetaAdded.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF file information
        PdfFileInfo pdfInfo = new PdfFileInfo(inputPath);

        // Add a custom metadata entry
        pdfInfo.SetMetaInfo("Project", "Alpha");

        // Save the PDF with the new metadata
        pdfInfo.Save(outputPath);

        Console.WriteLine($"Custom metadata added and saved to '{outputPath}'.");
    }
}