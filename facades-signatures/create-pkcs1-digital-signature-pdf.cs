// Create PKCS#1 Digital Signature for PDF using PdfFileSignature
//
// Demonstrates how to generate a PKCS#1 (PKCS#7) digital signature from a PFX certificate, apply it
// to a PDF with a custom visual appearance, and save the signed document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms; // PKCS7, SignatureCustomAppearance

class Program
{
    static void Main()
    {
        // Input PDF, output PDF, certificate file and its password
        const string inputPdf      = "input.pdf";
        const string outputPdf     = "signed_output.pdf";
        const string certPath      = "certificate.pfx";
        const string certPassword  = "certPassword";

        // Verify files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(certPath))
        {
            Console.Error.WriteLine($"Certificate file not found: {certPath}");
            return;
        }

        // Create the PKCS7 signature object (PKCS#1 style is handled internally)
        var pkcs7 = new PKCS7(certPath, certPassword)
        {
            Reason      = "Approved for distribution",
            Location    = "Head Office",
            ContactInfo = "contact@example.com",
            // Optional custom visual appearance
            CustomAppearance = new SignatureCustomAppearance
            {
                FontSize        = 8,
                ShowLocation    = true,
                ShowContactInfo = true,
                BackgroundColor = Aspose.Pdf.Color.FromArgb(80, 173, 216, 230) // light‑blue, semi‑transparent
            }
        };

        // Define the rectangle where the signature will appear (x, y, width, height) – points
        // NOTE: PdfFileSignature.Sign expects System.Drawing.Rectangle, not Aspose.Pdf.Rectangle
        var rect = new Rectangle(100, 100, 150, 50);

        // Sign the PDF using PdfFileSignature (page numbers are 1‑based)
        var signer = new PdfFileSignature();
        signer.BindPdf(inputPdf);
        // Use positional arguments – the overload does not support named parameters like "pageNumber"
        signer.Sign(
            1,                     // page number (1‑based)
            pkcs7.Reason,
            pkcs7.ContactInfo,
            pkcs7.Location,
            true,                  // visible signature flag
            rect,                  // signature rectangle
            pkcs7);                // PKCS7 signature object
        signer.Save(outputPdf);
        signer.Close();

        Console.WriteLine($"PDF signed successfully and saved to '{outputPdf}'.");
    }
}
