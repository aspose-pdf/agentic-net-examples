// Remove All Signatures from PDF
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileSignature to load a signed PDF, remove every
// digital signature, and save the resulting unsigned document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades; // PdfFileSignature resides here

class Program
{
    static void Main()
    {
        const string inputPath  = "signed_input.pdf";
        const string outputPath = "unsigned_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileSignature implements IDisposable, so wrap it in a using block
            using (PdfFileSignature signature = new PdfFileSignature())
            {
                // Load the signed PDF
                signature.BindPdf(inputPath);

                // Remove all existing signatures from the document
                // Use RemoveSignatures() to clear every signature (no parameters required)
                signature.RemoveSignatures();

                // Save the unsigned version
                signature.Save(outputPath);
            }

            Console.WriteLine($"Unsigned PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing PDF: {ex.Message}");
        }
    }
}
