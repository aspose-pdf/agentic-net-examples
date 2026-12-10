// Add PKCS#7 Digital Signature with Image Appearance to PDF
//
// Demonstrates how to apply a PKCS#7 digital signature to a PDF using Aspose.Pdf, set a custom
// image for the visible signature appearance, and save the signed document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using Aspose.Pdf.Facades;          // PdfFileSignature
using Aspose.Pdf.Forms;            // PKCS7, SignatureCustomAppearance

class Program
{
    static void Main()
    {
        const string inputPdf      = "input.pdf";
        const string outputPdf     = "signed_output.pdf";
        const string certificate   = "certificate.pfx";
        const string certPassword  = "password";
        const string signatureImg  = "signature.png";

        // Validate required files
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
        if (!File.Exists(signatureImg))
        {
            Console.Error.WriteLine($"Signature image not found: {signatureImg}");
            return;
        }

        // Create the PKCS#7 signature object and set its properties.
        var pkcs7 = new PKCS7(certificate, certPassword)
        {
            Reason      = "Document approval",
            Location    = "New York, USA",
            ContactInfo = "john.doe@example.com"
        };

        // Optional: customize the visual appearance (background colour, fonts, etc.)
        // pkcs7.CustomAppearance = new SignatureCustomAppearance { /* ... */ };

        // Bind the source PDF.
        var signer = new PdfFileSignature();
        signer.BindPdf(inputPdf);

        // Set the image that will be used for the signature appearance.
        signer.SignatureAppearance = signatureImg; // path to the PNG/JPG image

        // Define where the visible signature will be placed on the first page.
        // Rectangle(x, y, width, height) – coordinates are in points.
        var rect = new Rectangle(100, 100, 200, 50);

        // Sign the document. The overload parameters are:
        //   page number (1‑based), reason, contact, location, visible flag,
        //   rectangle, signature object.
        signer.Sign(
            1,                         // page number
            pkcs7.Reason,
            pkcs7.ContactInfo,
            pkcs7.Location,
            true,                      // make the signature visible (uses the image set above)
            rect,
            pkcs7);

        // Save the signed PDF.
        signer.Save(outputPdf);
        signer.Close();

        Console.WriteLine($"Signed PDF saved to '{outputPdf}'.");
    }
}
