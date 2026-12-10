// Add Visible PKCS#7 Detached Signature with Image
//
// Demonstrates how to apply a visible PKCS#7 detached digital signature to a PDF using
// Aspose.Pdf.Facades, including a custom appearance with an image and signature details.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms;
using Aspose.Pdf; // needed for Aspose.Pdf.Color
// Alias the System.Drawing.Rectangle type to avoid ambiguity with Aspose.Pdf.Rectangle
using DrawingRectangle = System.Drawing.Rectangle;

class Program
{
    static void Main()
    {
        // ---------------------------------------------------------------------
        // Input / output paths – adjust as needed for your environment
        // ---------------------------------------------------------------------
        const string inputPdfPath   = "input.pdf";
        const string outputPdfPath  = "signed_output.pdf";
        const string certPath       = "certificate.pfx";
        const string certPassword   = "certPassword";
        const string signatureImage = "signature.png";

        // ---------------------------------------------------------------------
        // Basic validation – stop early if any required file is missing
        // ---------------------------------------------------------------------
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
        if (!File.Exists(signatureImage))
        {
            Console.Error.WriteLine($"Signature image not found: {signatureImage}");
            return;
        }

        // ---------------------------------------------------------------------
        // Create a PKCS#7 *detached* signature object.  The constructor expects the
        // path to the PFX file and its password (not a byte[] nor a hash algorithm).
        // ---------------------------------------------------------------------
        var pkcs7Detached = new PKCS7Detached(certPath, certPassword)
        {
            Reason      = "Document approved",
            Location    = "New York, USA",
            ContactInfo = "john.doe@example.com",
            // Custom visual appearance – colours are Aspose.Pdf.Color, not System.Drawing.Color
            CustomAppearance = new SignatureCustomAppearance
            {
                FontFamilyName  = "Arial",
                FontSize        = 8,
                ForegroundColor = Aspose.Pdf.Color.DarkBlue,
                ShowReason      = true,
                ShowLocation    = true,
                ShowContactInfo = true
                // Image is supplied via the facade (see below)
            }
        };

        // ---------------------------------------------------------------------
        // Sign the PDF using the Facade API.  The image is set on the facade via
        // the SignatureAppearance property *before* calling Sign().
        // ---------------------------------------------------------------------
        using (var pdfSigner = new PdfFileSignature())
        {
            pdfSigner.BindPdf(inputPdfPath);
            pdfSigner.SignatureAppearance = signatureImage; // visible logo / hand‑written image

            // Define the rectangle where the visible signature will be placed.
            // (x, y, width, height) – coordinates are in points (1/72 inch).
            var visibleRect = new DrawingRectangle(100, 100, 200, 100);

            // Sign overload takes positional arguments only.
            pdfSigner.Sign(
                1,                                 // page number (1‑based)
                pkcs7Detached.Reason,              // reason
                pkcs7Detached.ContactInfo,         // contact info
                pkcs7Detached.Location,            // location
                true,                              // make signature visible
                visibleRect,                       // rectangle for appearance
                pkcs7Detached);                    // the signature object

            pdfSigner.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF signed successfully and saved to '{outputPdfPath}'.");
    }
}
