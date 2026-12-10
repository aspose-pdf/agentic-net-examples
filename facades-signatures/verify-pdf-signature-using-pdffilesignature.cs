// Verify PDF Signature Using PdfFileSignature
//
// Demonstrates loading a PDF, binding it to PdfFileSignature, verifying a specific digital
// signature, and writing the verification result to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "outcome11.txt";
        const string signatureName = "Signature11";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // PdfFileSignature is a Facades class used for digital signature operations.
        // It implements IDisposable, so we wrap it in a using block.
        using (PdfFileSignature pdfSignature = new PdfFileSignature())
        {
            // Bind the PDF document to the signature handler.
            pdfSignature.BindPdf(pdfPath);

            // Verify the specified signature. The method returns true if the signature is valid.
            bool isValid = pdfSignature.VerifySignature(signatureName);

            // Write the verification result to a text file.
            string resultText = isValid
                ? $"Signature '{signatureName}' is valid."
                : $"Signature '{signatureName}' is invalid.";

            File.WriteAllText(outputPath, resultText);
            Console.WriteLine($"Verification result written to '{outputPath}'.");
        }
    }
}