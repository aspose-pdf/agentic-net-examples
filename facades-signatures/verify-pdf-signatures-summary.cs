// Verify PDF Signatures and Generate Summary
//
// The example loads a PDF, binds it to PdfFileSignature, enumerates all digital signatures,
// verifies each one, and writes a validation summary to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms; // for SignatureName

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string summaryPath = "summary.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // PdfFileSignature implements IDisposable, so wrap it in a using block.
        using (PdfFileSignature signatureHandler = new PdfFileSignature())
        {
            // Bind the PDF document to the signature handler.
            signatureHandler.BindPdf(inputPdf);

            // Retrieve the list of signatures present in the document.
            var signatureNames = signatureHandler.GetSignatureNames(true);
            int signatureCount = signatureNames.Count;

            // Prepare the summary text.
            StringBuilder summary = new StringBuilder();
            summary.AppendLine($"Total signatures: {signatureCount}");

            // Verify each signature individually.
            foreach (SignatureName sigName in signatureNames)
            {
                bool isValid = signatureHandler.VerifySignature(sigName);
                summary.AppendLine($"Signature {sigName.Name}: {(isValid ? "Valid" : "Invalid")}");
            }

            // Write the summary to a text file.
            try
            {
                File.WriteAllText(summaryPath, summary.ToString());
                Console.WriteLine($"Signature verification summary written to '{summaryPath}'.");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to write summary: {ex.Message}");
            }
        }
    }
}
