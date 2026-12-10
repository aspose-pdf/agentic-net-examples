// Remove First Signature from PDF using PdfFileSignature
//
// Shows how to load a signed PDF, get its signature names, delete the first signature, and save the
// resulting document without that signature.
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
        const string inputPath  = "signed_input.pdf";
        const string outputPath = "unsigned_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileSignature implements IDisposable – wrap it in a using block.
            using (PdfFileSignature pdfSignature = new PdfFileSignature())
            {
                // Load the PDF that contains signatures.
                pdfSignature.BindPdf(inputPath);

                // Retrieve the list of signature names. The overload with a bool returns
                // all signatures (including invalid ones) – we only need the first one.
                var signatureNames = pdfSignature.GetSignatureNames(true);
                if (signatureNames != null && signatureNames.Count > 0)
                {
                    // RemoveSignature expects a SignatureName object, not an index.
                    pdfSignature.RemoveSignature(signatureNames[0]);
                }
                else
                {
                    Console.WriteLine("No signatures found in the document.");
                }

                // Save the modified PDF without the removed signature.
                pdfSignature.Save(outputPath);
            }

            Console.WriteLine($"Signature removed. Result saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
