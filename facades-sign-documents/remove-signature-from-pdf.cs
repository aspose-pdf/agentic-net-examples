// Remove Signature from PDF
//
// Demonstrates how to bind a signed PDF, remove a specific digital signature by name, and save the
// resulting unsigned document using Aspose.Pdf.Facades.
//
// Aspose.PDF for .NET 26.11.0 example (Facades sign documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "signed.pdf";
        const string outputPath = "unsigned.pdf";
        const string signatureName = "ApprovalSignature";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Bind the PDF file to the PdfFileSignature facade
            PdfFileSignature pdfSignature = new PdfFileSignature();
            pdfSignature.BindPdf(inputPath);

            // Remove the signature with the specified name
            pdfSignature.RemoveSignature(signatureName);

            // Save the modified PDF
            pdfSignature.Save(outputPath);

            Console.WriteLine($"Signature '{signatureName}' removed. Output saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
