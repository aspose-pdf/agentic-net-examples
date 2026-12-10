// Remove All Signatures from a PDF
//
// Demonstrates how to load a PDF, bind it to Aspose.Pdf's signature handler, remove every existing
// digital signature, and save the cleaned document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms; // for SignatureName

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "cleaned.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Bind the PDF file to the signature handler
            using var signatureHandler = new PdfFileSignature();
            signatureHandler.BindPdf(inputPath);

            // Remove all existing signatures
            // GetSignatureNames(true) returns a list of SignatureName objects.
            var signatureNames = signatureHandler.GetSignatureNames(true);
            if (signatureNames != null && signatureNames.Count > 0)
            {
                // Remove each signature individually (or call RemoveSignatures())
                foreach (SignatureName name in signatureNames)
                {
                    signatureHandler.RemoveSignature(name);
                }
            }

            // Save the cleaned PDF
            signatureHandler.Save(outputPath);
            // Close is called automatically by the using statement

            Console.WriteLine($"Cleaned PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
