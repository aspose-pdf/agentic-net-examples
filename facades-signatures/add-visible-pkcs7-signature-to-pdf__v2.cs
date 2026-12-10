// Add Visible PKCS#7 Signature to PDF
//
// Shows how to bind a PDF, create a PKCS#7 digital signature, apply it as a visible signature with
// optional image, and save the signed document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        // Paths – adjust as needed
        const string inputPdfPath   = "input.pdf";
        const string outputPdfPath  = "signed_output.pdf";
        const string certificatePath = "certificate.pfx";
        const string certPassword   = "certPassword";
        const string signatureImagePath = "signature.png"; // optional image for visible signature

        // Basic validation
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(certificatePath))
        {
            Console.Error.WriteLine($"Certificate file not found: {certificatePath}");
            return;
        }

        // Create a PKCS#7 signature object (the actual digital signature)
        var pkcs7 = new PKCS7(certificatePath, certPassword)
        {
            Reason      = "Document signed",
            Location    = "Location",
            ContactInfo = string.Empty // empty to suppress contact info text
        };

        // Optional: set a custom appearance image for the signature
        if (File.Exists(signatureImagePath))
        {
            // PdfFileSignature exposes a simple string property for an image file path.
            // The image will be used as the foreground of the visible signature.
        }

        // Bind, sign and save
        using (var signer = new PdfFileSignature())
        {
            signer.BindPdf(inputPdfPath);

            // If an image is supplied, assign it to the SignatureAppearance property.
            if (File.Exists(signatureImagePath))
                signer.SignatureAppearance = signatureImagePath;

            // Define the rectangle (x, y, width, height) for the visible signature.
            // System.Drawing.Rectangle is required – not Aspose.Pdf.Rectangle.
            var rect = new System.Drawing.Rectangle(100, 100, 200, 60);

            // Sign page 1. The overload is:
            // Sign(int page, string reason, string contact, string location,
            //      bool visible, System.Drawing.Rectangle rect, Signature signature)
            signer.Sign(1, "Document signed", string.Empty, "Location", true, rect, pkcs7);

            // Save the signed PDF.
            signer.Save(outputPdfPath);
        }

        Console.WriteLine($"Signed PDF saved to '{outputPdfPath}'.");
    }
}
