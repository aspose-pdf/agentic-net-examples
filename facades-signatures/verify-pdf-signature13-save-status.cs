// Verify PDF Signature13 and Save Result
//
// Demonstrates how to bind a PDF to Aspose.Pdf.Facades.PdfFileSignature, verify a specific digital
// signature named 'Signature13', and write the verification outcome to a text file.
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
        const string statusPath = "status13.txt";
        const string signatureName = "Signature13";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        try
        {
            // Bind the PDF to the signature handler.
            PdfFileSignature pdfSignature = new PdfFileSignature();
            pdfSignature.BindPdf(pdfPath);

            // Verify the specified signature.
            var verificationResult = pdfSignature.VerifySignature(signatureName);

            // Write the verification status to a text file.
            File.WriteAllText(statusPath, verificationResult.ToString());

            Console.WriteLine($"Signature '{signatureName}' verification result: {verificationResult}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}