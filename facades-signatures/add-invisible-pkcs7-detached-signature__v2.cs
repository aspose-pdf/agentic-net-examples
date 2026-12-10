// Add Invisible PKCS#7 Detached Signature to PDF
//
// Demonstrates how to apply an invisible PKCS#7 detached digital signature on page five of a PDF
// using Aspose.Pdf.Facades.PdfFileSignature and save the signed document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.Drawing;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms; // PKCS7, SignatureCustomAppearance, Signature

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "signed_output.pdf";
        const string certificate = "certificate.pfx";
        const string certPassword = "password";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }

        if (!File.Exists(certificate))
        {
            Console.Error.WriteLine($"Certificate file not found: {certificate}");
            return;
        }

        // Create a PKCS#7 detached signature object.
        var pkcs7 = new PKCS7(certificate, certPassword)
        {
            // Reason, Location and ContactInfo are optional; empty strings suppress visible text.
            Reason = "Document signed",
            Location = "",
            ContactInfo = "",
            // Optional custom appearance – not required for an invisible signature.
            CustomAppearance = new SignatureCustomAppearance
            {
                // Fully transparent background (alpha = 0).
                BackgroundColor = Aspose.Pdf.Color.FromArgb(0, 0, 0, 0)
            }
        };

        // PdfFileSignature implements IDisposable – wrap in using.
        using (var signer = new PdfFileSignature())
        {
            // Load the PDF to be signed.
            signer.BindPdf(inputPdf);

            // Invisible signature: visible = false, rectangle can be zero‑size.
            var rect = new Rectangle(0, 0, 0, 0);

            // Use positional arguments to match the overload exactly.
            signer.Sign(
                5,                     // page number (1‑based)
                pkcs7.Reason,
                pkcs7.ContactInfo,
                pkcs7.Location,
                false,                 // invisible
                rect,
                pkcs7);                // PKCS#7 detached signature

            // Save the signed PDF.
            signer.Save(outputPdf);
        }

        Console.WriteLine($"Signed PDF saved to '{outputPdf}'.");
    }
}
