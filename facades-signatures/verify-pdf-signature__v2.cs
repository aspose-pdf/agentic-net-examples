// Verify PDF Signature Using PdfFileSignature
//
// Demonstrates how to bind a PDF file to a PdfFileSignature object, verify a specific digital
// signature, and save the (unchanged) PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string signatureName = "Signature3";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Bind the PDF file to the PdfFileSignature object
            PdfFileSignature pdfSignature = new PdfFileSignature();
            pdfSignature.BindPdf(inputPath);

            // Verify the specified signature
            bool isValid = pdfSignature.VerifySignature(signatureName);
            Console.WriteLine($"Signature '{signatureName}' valid: {isValid}");

            // Save the (unchanged) PDF to a new file
            pdfSignature.Save(outputPath);
            Console.WriteLine($"PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}