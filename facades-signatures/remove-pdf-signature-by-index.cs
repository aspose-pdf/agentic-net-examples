// Remove PDF Signature by Index
//
// Demonstrates loading a signed PDF, enumerating its signatures, removing a specific signature
// identified by its zero‑based index, and saving the resulting PDF using Aspose.Pdf.Facades.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "signed.pdf";      // source PDF with signatures
        const string outputPath = "unsigned.pdf";    // result PDF after removal
        const int    sigIndex   = 0;                 // zero‑based index of the signature to remove

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfFileSignature implements IDisposable, so wrap it in a using block.
        using (PdfFileSignature pdfSignature = new PdfFileSignature())
        {
            // Load the PDF document.
            pdfSignature.BindPdf(inputPath);

            // Retrieve the list of existing signatures.
            var signatures = pdfSignature.GetSignatureNames();
            if (sigIndex < 0 || sigIndex >= signatures.Count)
            {
                Console.Error.WriteLine($"Signature index {sigIndex} is out of range (0‑{signatures.Count - 1}).");
                return;
            }

            // Remove the signature at the specified index. RemoveSignature expects the signature name (string).
            string signatureName = signatures[sigIndex].Name;
            pdfSignature.RemoveSignature(signatureName);

            // Save the modified PDF.
            pdfSignature.Save(outputPath);
        }

        Console.WriteLine($"Signature at index {sigIndex} removed. Output saved to '{outputPath}'.");
    }
}
