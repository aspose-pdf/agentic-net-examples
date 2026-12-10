// Verify PDF Signature with PdfFileSignature
//
// The example loads a PDF, binds it to a PdfFileSignature facade, verifies the digital signature
// named "Signature2", and writes the verification result to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths for the input PDF and the output text file
        const string pdfPath = "input.pdf";
        const string outputPath = "signed2.txt";

        // Verify that the PDF exists before proceeding
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Create a PdfFileSignature instance (no IDisposable implementation)
        PdfFileSignature signatureFacade = new PdfFileSignature();

        // Bind the PDF file to the signature facade
        signatureFacade.BindPdf(pdfPath);

        // Verify the signature named "Signature2"
        bool isSignatureValid = signatureFacade.VerifySignature("Signature2");

        // Prepare a human‑readable result string
        string resultText = isSignatureValid
            ? "Signature2 is valid."
            : "Signature2 verification failed.";

        // Write the verification outcome to the text file
        File.WriteAllText(outputPath, resultText);

        // Inform the user
        Console.WriteLine($"Verification result written to '{outputPath}'.");
    }
}