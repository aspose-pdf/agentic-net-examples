// Remove Specific Signature from PDF using PdfFileSignature
//
// Demonstrates loading a PDF, binding the PdfFileSignature facade, removing a signature named
// "Signature5", verifying its removal, and saving the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string signatureName = "Signature5";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Bind the PdfFileSignature facade to the document
            PdfFileSignature pdfSignature = new PdfFileSignature();
            pdfSignature.BindPdf(doc);

            // Find the signature name object
            var sigNames = pdfSignature.GetSignatureNames(true);
            var targetSig = sigNames.FirstOrDefault(sn => sn.Name.Equals(signatureName, StringComparison.OrdinalIgnoreCase));

            if (targetSig != null)
            {
                // Remove the specified signature using the overload that accepts SignatureName
                pdfSignature.RemoveSignature(targetSig);
            }
            else
            {
                Console.WriteLine($"Signature '{signatureName}' not found; nothing to remove.");
            }

            // Verify that the signature has been removed
            bool stillExists = pdfSignature.GetSignatureNames(true).Any(sn => sn.Name.Equals(signatureName, StringComparison.OrdinalIgnoreCase));
            Console.WriteLine(stillExists
                ? $"Signature '{signatureName}' still present."
                : $"Signature '{signatureName}' successfully removed.");

            // Save the modified PDF
            pdfSignature.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
