// Remove All Signatures from a PDF
//
// Demonstrates how to bind a PDF with PdfFileSignature, enumerate all existing signature fields,
// remove each one, and save the resulting unsigned document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "unsigned_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Error: File not found – {inputPath}");
            return;
        }

        // PdfFileSignature does NOT implement IDisposable, so no using block.
        PdfFileSignature signatureFacade = new PdfFileSignature();

        // Bind the PDF file to the facade.
        signatureFacade.BindPdf(inputPath);

        // Retrieve all existing signature field names.
        IList<SignatureName> signatureNames = signatureFacade.GetSignatureNames();

        // Remove each signature sequentially.
        foreach (SignatureName sigName in signatureNames)
        {
            try
            {
                // Use the non‑obsolete overload that accepts a SignatureName instance.
                signatureFacade.RemoveSignature(sigName);
                Console.WriteLine($"Removed signature: {sigName}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to remove signature '{sigName}': {ex.Message}");
            }
        }

        // Save the resulting PDF without signatures.
        signatureFacade.Save(outputPath);
        Console.WriteLine($"Unsigned PDF saved to '{outputPath}'.");
    }
}
