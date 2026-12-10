// Remove Signature from PDF using PdfFileSignature
//
// Demonstrates how to bind a signed PDF with Aspose.Pdf.Facades.PdfFileSignature, remove all
// signatures, and save the cleaned document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "signed.pdf";
        const string outputPath = "cleaned.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Bind the signed PDF to the PdfFileSignature object
            PdfFileSignature signature = new PdfFileSignature();
            signature.BindPdf(inputPath);

            // Remove all signatures and save the cleaned document
            signature.RemoveSignature(outputPath);

            Console.WriteLine($"Signature removed. Clean PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}