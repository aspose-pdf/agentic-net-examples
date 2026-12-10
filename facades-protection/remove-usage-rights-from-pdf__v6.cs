// Remove Usage Rights from PDF
//
// Demonstrates how to load a PDF, bind it with PdfFileSignature, remove any usage rights, and save
// the cleaned document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades protection), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "cleaned.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileSignature implements IDisposable, so wrap it in a using block.
            using (PdfFileSignature signature = new PdfFileSignature())
            {
                // Load the PDF document.
                signature.BindPdf(inputPath);

                // Directly remove any usage rights without checking first.
                signature.RemoveUsageRights();

                // Save the cleaned PDF.
                signature.Save(outputPath);
            }

            Console.WriteLine($"Usage rights removed. Clean PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}