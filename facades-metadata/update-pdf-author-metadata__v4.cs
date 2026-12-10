// Update PDF Author Metadata with PdfFileInfo
//
// Demonstrates how to load a PDF using PdfFileInfo, modify the Author metadata field, and save the
// updated document to a new file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "UpdatedMetadata.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfFileInfo implements IDisposable – use a using block for deterministic cleanup
        using (PdfFileInfo pdfInfo = new PdfFileInfo())
        {
            // Load the PDF file into the PdfFileInfo object
            pdfInfo.BindPdf(inputPath);

            // Update the Author metadata field
            pdfInfo.Author = "John Doe";

            // Save the modified PDF to a new file
            pdfInfo.Save(outputPath);
        }

        Console.WriteLine($"Metadata updated and saved to '{outputPath}'.");
    }
}