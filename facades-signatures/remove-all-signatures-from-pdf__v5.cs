// Remove All Signatures from a PDF
//
// Shows how to load a PDF with PdfFileSignature, enumerate and delete every existing signature,
// verify that none remain, and save the resulting unsigned document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Facades; // for SignatureName

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF into the PdfFileSignature facade.
            using (var pdfSignature = new PdfFileSignature())
            {
                pdfSignature.BindPdf(inputPath);

                // Retrieve all existing signature names (as SignatureName objects).
                var existingSignatures = pdfSignature.GetSignatureNames(true); // true => only active signatures

                // Remove each signature using the overload that accepts SignatureName.
                foreach (var sigName in existingSignatures)
                {
                    pdfSignature.RemoveSignature(sigName);
                }

                // Verify that no signatures remain.
                if (pdfSignature.ContainsSignature())
                {
                    Console.Error.WriteLine("Some signatures are still present after removal.");
                }
                else
                {
                    Console.WriteLine("All signatures successfully removed.");
                }

                // Save the resulting PDF without signatures.
                pdfSignature.Save(outputPath);
            }

            Console.WriteLine($"Saved file to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
