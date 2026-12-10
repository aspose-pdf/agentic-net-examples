// Apply PKCS#7 Detached Signature with Visual Appearance
//
// Demonstrates how to bind a PDF, define a 200x100 rectangle, apply a PKCS#7 detached digital
// signature, and save the signed document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // for Rectangle and Color
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms; // PKCS7, SignatureCustomAppearance, etc.

class Program
{
    static void Main()
    {
        // Paths to the input PDF, output PDF and the signing certificate (PKCS#12)
        const string inputPdfPath   = "input.pdf";
        const string outputPdfPath  = "signed_output.pdf";
        const string certPath       = "certificate.pfx";
        const string certPassword   = "certPassword";

        // Verify that the required files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(certPath))
        {
            Console.Error.WriteLine($"Certificate file not found: {certPath}");
            return;
        }

        // ---------------------------------------------------------------------
        // 1. Create the PKCS#7 detached signature object.
        //    The PKCS7 class lives in Aspose.Pdf.Forms.
        // ---------------------------------------------------------------------
        var pkcs7 = new PKCS7(certPath, certPassword)
        {
            Reason      = "Document approval",
            Location    = "Office",
            ContactInfo = "john.doe@example.com"
            // The signature type is detached by default for PKCS7; no extra flag needed.
            // If a custom visual appearance is required, configure it here.
            // CustomAppearance = new SignatureCustomAppearance { ... }
        };

        // ---------------------------------------------------------------------
        // 2. Bind the source PDF and apply the signature.
        // ---------------------------------------------------------------------
        var signer = new PdfFileSignature();
        signer.BindPdf(inputPdfPath);

        // Define a 200x100 rectangle (lower‑left corner at (100,100)).
        // System.Drawing.Rectangle uses (x, y, width, height).
        var rect = new System.Drawing.Rectangle(100, 100, 200, 100);

        // Sign page 1. Use positional arguments (or correct parameter names) to match the overload.
        // Overload: Sign(int page, string reason, string contactInfo, string location,
        //               bool visible, System.Drawing.Rectangle rect, Signature signature)
        signer.Sign(
            1,                     // page number (1‑based)
            pkcs7.Reason,          // reason
            pkcs7.ContactInfo,     // contactInfo (parameter name is contactInfo, not contact)
            pkcs7.Location,        // location
            true,                  // visible appearance
            rect,                  // rectangle defining the appearance location
            pkcs7);                // the PKCS7 signature object

        // Save the signed PDF.
        signer.Save(outputPdfPath);
        signer.Close();

        Console.WriteLine($"Signed PDF saved to '{outputPdfPath}'.");
    }
}
