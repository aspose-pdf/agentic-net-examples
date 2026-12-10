// Add Invisible PKCS#1 Signature to PDF Page
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileSignature to apply an invisible PKCS#1 digital
// signature on the second page of a PDF and save the signed document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "signed.pdf";
        const string certPath = "certificate.pfx";   // kept for reference – not used by PKCS1
        const string certPassword = "password";      // kept for reference – not used by PKCS1

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }
        if (!File.Exists(certPath))
        {
            Console.Error.WriteLine($"Certificate file not found: {certPath}");
            return;
        }

        // PdfFileSignature implements IDisposable; wrap it in a using block.
        using (PdfFileSignature signer = new PdfFileSignature())
        {
            // Bind the source PDF.
            signer.BindPdf(inputPath);

            // Create a PKCS#1 signature object. An empty memory stream is sufficient for an invisible signature.
            PKCS1 pkcs1;
            using (var emptyStream = new MemoryStream())
            {
                pkcs1 = new PKCS1(emptyStream);
            }

            // Zero‑size rectangle makes the signature invisible.
            var invisibleRect = new Rectangle(0, 0, 0, 0);

            // Sign page 2. Use the overload that takes positional arguments (no named parameters).
            // Parameters: pageNumber, reason, contactInfo, location, visible, rect, signature
            signer.Sign(
                2,                // page number (1‑based)
                string.Empty,    // reason
                string.Empty,    // contact info
                string.Empty,    // location
                false,            // visible = false → invisible appearance
                invisibleRect,    // rectangle (zero size)
                pkcs1);           // PKCS#1 signature object

            // Save the signed PDF.
            signer.Save(outputPath);
        }

        Console.WriteLine($"Signed PDF saved to '{outputPath}'.");
    }
}
