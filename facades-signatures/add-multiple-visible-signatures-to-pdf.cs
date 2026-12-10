// Add Multiple Visible Signatures to a PDF using PdfFileSignature
//
// Demonstrates how to bind a PDF, apply two visible digital signatures on different pages, and save
// the resulting multi‑signed document using Aspose.Pdf.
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
        const string inputPdf       = "input.pdf";          // original PDF
        const string certFile       = "certificate.pfx";    // signing certificate
        const string certPassword   = "certPassword";       // certificate password
        const string signedPdfPage1 = "signed_page1.pdf";   // intermediate file after first signature
        const string signedPdfFinal = "signed_multi.pdf";   // final multi‑signed PDF

        // Verify required files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(certFile))
        {
            Console.Error.WriteLine($"Certificate file not found: {certFile}");
            return;
        }

        // Prepare the PKCS7 signature object (Aspose.Pdf.Forms)
        PKCS7 pkcs = new PKCS7(certFile, certPassword);

        // Define a visible signature rectangle (x, y, width, height)
        // The original example used left=100, bottom=100, right=200, top=150
        // => width = 200-100 = 100, height = 150-100 = 50
        Rectangle signatureRect = new Rectangle(100, 100, 100, 50);

        // -------------------------------------------------
        // First signature – placed on page 1
        // -------------------------------------------------
        using (PdfFileSignature signer = new PdfFileSignature())
        {
            signer.BindPdf(inputPdf);
            // Positional arguments are used because the overload does not expose named parameters in older versions.
            signer.Sign(
                1,                     // page number (1‑based)
                "First signature",   // reason
                "contact@example.com", // contact info
                "Location",          // location
                true,                  // visible signature flag
                signatureRect,         // signature rectangle
                pkcs);                 // PKCS7 object
            signer.Save(signedPdfPage1);
        }

        // -------------------------------------------------
        // Second signature – placed on page 2 of the already signed PDF
        // -------------------------------------------------
        using (PdfFileSignature signer = new PdfFileSignature())
        {
            signer.BindPdf(signedPdfPage1);
            signer.Sign(
                2,                     // page number (1‑based)
                "Second signature",  // reason
                "contact@example.com", // contact info
                "Location",          // location
                true,                  // visible signature flag
                signatureRect,         // signature rectangle
                pkcs);                 // PKCS7 object
            signer.Save(signedPdfFinal);
        }

        Console.WriteLine($"Multi‑signed PDF saved to '{signedPdfFinal}'.");
    }
}
