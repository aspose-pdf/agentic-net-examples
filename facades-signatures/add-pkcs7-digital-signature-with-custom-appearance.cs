// Add PKCS#7 Digital Signature with Custom Appearance to PDF
//
// Demonstrates signing a PDF with a PKCS#7 certificate, setting custom reason, contact and
// location, and applying a custom image visual appearance using Aspose.Pdf.Facades.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms; // PKCS7, SignatureCustomAppearance

class Program
{
    static void Main()
    {
        // Input PDF to be signed
        const string inputPdf   = "document.pdf";
        // Output signed PDF
        const string outputPdf  = "document_signed.pdf";
        // PKCS#7 certificate (PFX) and its password
        const string certPath   = "certificate.pfx";
        const string certPass   = "certPassword";
        // Appearance image for the signature field
        const string appearanceImg = "signature.png";

        // Custom signature properties
        const string reason   = "Approved for release";
        const string contact  = "john.doe@example.com";
        const string location = "New York, USA";

        // Validate required files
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
        if (!File.Exists(appearanceImg))
        {
            Console.Error.WriteLine($"Signature appearance image not found: {appearanceImg}");
            return;
        }

        try
        {
            // Prepare the PKCS#7 signature object.
            var pkcs7 = new PKCS7(certPath, certPass)
            {
                Reason      = reason,
                Location    = location,
                ContactInfo = contact,
                // Configure a custom visual appearance – the image itself is set on the facade.
                CustomAppearance = new SignatureCustomAppearance
                {
                    IsForegroundImage = true, // draw the image in front of the default text
                    ShowReason        = false,
                    ShowLocation      = false,
                    ShowContactInfo   = false,
                    // Optional: you can also set background/foreground colors, font, etc.
                }
            };

            // Create the Facades signer and bind the source PDF.
            var signer = new PdfFileSignature();
            signer.BindPdf(inputPdf);

            // Assign the image that will be used for the visual signature.
            signer.SignatureAppearance = appearanceImg;

            // Define where the visual signature will be placed (page 1, x, y, width, height).
            var rect = new System.Drawing.Rectangle(100, 100, 200, 60);

            // Sign the document. The overload used is:
            // Sign(int pageNumber, string reason, string contactInfo, string location,
            //      bool visible, System.Drawing.Rectangle rect, Signature signature)
            signer.Sign(
                1,          // page number (1‑based)
                reason,
                contact,
                location,
                true,       // visible = true because we supplied a custom appearance
                rect,
                pkcs7);

            // Save the signed PDF.
            signer.Save(outputPdf);
            signer.Close();

            Console.WriteLine($"PDF signed successfully: {outputPdf}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during signing: {ex.Message}");
        }
    }
}
