// Remove All Signatures from a PDF using PdfFileSignature
//
// Demonstrates how to bind a PDF with PdfFileSignature, enumerate and delete all existing digital
// signatures, verify removal, and save the unsigned document.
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
        const string inputPath = "input.pdf";
        const string outputPath = "unsigned_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileSignature implements IDisposable; ensure deterministic disposal
            using (PdfFileSignature pdfSignature = new PdfFileSignature())
            {
                // Bind the PDF document to the signature handler
                pdfSignature.BindPdf(inputPath);

                // Retrieve all existing signature names
                var signatureNames = pdfSignature.GetSignatureNames();

                // Remove each signature found
                foreach (var name in signatureNames)
                {
                    pdfSignature.RemoveSignature(name);
                }

                // Confirm that no signatures remain
                var remaining = pdfSignature.GetSignatureNames();
                if (remaining.Count == 0)
                {
                    Console.WriteLine("All signatures have been removed.");
                }
                else
                {
                    Console.WriteLine($"Signatures still present: {remaining.Count}");
                }

                // Save the unsigned PDF document
                pdfSignature.Save(outputPath);
            }

            Console.WriteLine($"Unsigned PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}