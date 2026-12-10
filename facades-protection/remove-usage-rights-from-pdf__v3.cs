// Remove Usage Rights from PDF using PdfFileSignature
//
// Demonstrates how to bind an existing PDF with the PdfFileSignature facade, remove any embedded
// usage rights, and save the resulting document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades protection), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "resulting.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Create the PdfFileSignature facade (does not implement IDisposable)
        PdfFileSignature pdfSignature = new PdfFileSignature();

        // Bind the existing PDF document to the facade
        pdfSignature.BindPdf(inputPath);

        // Remove any usage rights present in the PDF (no pre‑check required)
        pdfSignature.RemoveUsageRights();

        // Save the modified PDF to the specified output file
        pdfSignature.Save(outputPath);

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}