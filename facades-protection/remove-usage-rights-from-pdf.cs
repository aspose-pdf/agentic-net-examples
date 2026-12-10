// Remove Usage Rights from PDF
//
// Shows how to load a PDF with PdfFileSignature, detect Adobe usage rights, remove them if present,
// and save the cleaned document.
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

        // PdfFileSignature implements IDisposable, so wrap it in a using block.
        using (PdfFileSignature signature = new PdfFileSignature())
        {
            // Load the PDF document into the signature handler.
            signature.BindPdf(inputPath);

            // Check for usage rights (e.g., Adobe LiveCycle rights) and remove them if present.
            if (signature.ContainsUsageRights())
            {
                signature.RemoveUsageRights();
            }

            // Save the cleaned PDF.
            signature.Save(outputPath);
        }

        Console.WriteLine($"Cleaned PDF saved to '{outputPath}'.");
    }
}
