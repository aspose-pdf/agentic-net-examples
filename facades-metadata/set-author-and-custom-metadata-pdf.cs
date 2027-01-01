// Set Author and Custom Metadata in PDF using PdfFileInfo
//
// Demonstrates how to load a PDF with PdfFileInfo, assign the standard Author property, add a
// custom metadata entry, and save the updated document.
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
        const string outputPath = "AuthorDept.pdf";

        // Verify the source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF file information (metadata) using the Facades API
        PdfFileInfo pdfInfo = new PdfFileInfo(inputPath);

        // Set the standard Author property
        pdfInfo.Author = "John Doe";

        // Add a custom metadata entry: Dept = Finance
        pdfInfo.SetMetaInfo("Dept", "Finance");

        // Save the PDF with the updated metadata
        pdfInfo.Save(outputPath);

        Console.WriteLine($"PDF saved with updated metadata to '{outputPath}'.");
    }
}