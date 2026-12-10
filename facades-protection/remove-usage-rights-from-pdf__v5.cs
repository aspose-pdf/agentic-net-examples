// Remove Usage Rights from PDF using PdfFileSignature
//
// Demonstrates how to bind a PDF with PdfFileSignature, detect existing usage rights, remove them
// if present, and save the resulting document.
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
        const string outputPath = "final.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF to PdfFileSignature facade and work with usage rights
        using (PdfFileSignature signature = new PdfFileSignature())
        {
            // Bind directly from file path (no need to create a Document instance)
            signature.BindPdf(inputPath);

            // ContainsUsageRights is a method, so invoke it
            bool hasRights = signature.ContainsUsageRights();

            if (hasRights)
            {
                // Remove usage rights when present
                signature.RemoveUsageRights();
                Console.WriteLine("Usage rights removed.");
            }
            else
            {
                Console.WriteLine("No usage rights found; document left unchanged.");
            }

            // Save the resulting PDF (whether modified or not)
            signature.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved as '{outputPath}'.");
    }
}
