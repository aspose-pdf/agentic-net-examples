// Set PDF Metadata (Author, Title, Keywords) with PdfFileInfo
//
// This example demonstrates how to use Aspose.Pdf.Facades.PdfFileInfo to load an existing PDF,
// assign Author, Title, and Keywords metadata properties, and save the updated document.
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
        const string outputPath = "FullMetadata.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfFileInfo implements IDisposable, so wrap it in a using block
        using (PdfFileInfo pdfInfo = new PdfFileInfo())
        {
            // Load the PDF to be edited
            pdfInfo.BindPdf(inputPath);

            // Set the desired metadata properties simultaneously
            pdfInfo.Author   = "John Doe";
            pdfInfo.Title    = "Sample Document";
            pdfInfo.Keywords = "Aspose, PDF, Metadata";

            // Save the PDF with the updated metadata
            pdfInfo.Save(outputPath);
        }

        Console.WriteLine($"Metadata updated and saved to '{outputPath}'.");
    }
}