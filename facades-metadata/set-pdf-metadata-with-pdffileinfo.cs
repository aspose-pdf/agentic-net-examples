// Set PDF Metadata Using PdfFileInfo
//
// Demonstrates loading an existing PDF, setting the Author, Title, and Keywords properties
// simultaneously via PdfFileInfo, and saving the updated document.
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
        const string outputPath = "FullMetadata.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfFileInfo implements IDisposable – wrap it in a using block
        using (PdfFileInfo pdfInfo = new PdfFileInfo())
        {
            // Bind the existing PDF file
            pdfInfo.BindPdf(inputPath);

            // Set metadata properties simultaneously
            pdfInfo.Author   = "John Doe";
            pdfInfo.Title    = "Sample Document";
            pdfInfo.Keywords = "Aspose, PDF, Metadata";

            // Save the PDF with the updated metadata
            pdfInfo.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with full metadata to '{outputPath}'.");
    }
}