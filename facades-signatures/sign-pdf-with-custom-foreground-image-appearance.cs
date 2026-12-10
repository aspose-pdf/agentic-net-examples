// Sign PDF with Custom Foreground Image Appearance
//
// Shows how to load a PDF, apply a digital signature with a custom foreground image using
// SignatureCustomAppearance, and save the signed document with Aspose.Pdf.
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
        // Input and output file paths
        const string inputPdfPath   = "input.pdf";
        const string outputPdfPath  = "signed_output.pdf";
        const string signatureImage = "signature.png";   // Image to overlay on the signature
        const string certPath       = "certificate.pfx"; // Signing certificate (PKCS#12)
        const string certPassword   = "certPassword";

        // Optional signature metadata
        const string reason   = "Document approved";
        const string location = "New York, USA";

        // Verify that required files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(signatureImage))
        {
            Console.Error.WriteLine($"Signature image not found: {signatureImage}");
            return;
        }
        if (!File.Exists(certPath))
        {
            Console.Error.WriteLine($"Certificate file not found: {certPath}");
            return;
        }

        try
        {
            // Create the PdfFileSignature facade (does NOT implement IDisposable)
            var pdfSignature = new PdfFileSignature();

            // Bind the source PDF file
            pdfSignature.BindPdf(inputPdfPath);

            // Set the image that will be used as the visual appearance of the signature
            pdfSignature.SignatureAppearance = signatureImage;

            // Build the PKCS#7 signature object and attach a custom appearance
            var pkcs7 = new PKCS7(certPath, certPassword)
            {
                Reason = reason,
                Location = location,
                ContactInfo = string.Empty, // suppress contact info text
                CustomAppearance = new SignatureCustomAppearance
                {
                    IsForegroundImage = true, // draw the image in front of the appearance
                    FontSize = 8,
                    ShowReason = false,
                    ShowLocation = false,
                    ShowContactInfo = false
                }
            };

            // Define the rectangle where the signature will be placed (first page)
            var rect = new Rectangle(100, 100, 150, 50); // x, y, width, height

            // Sign the document. Use positional arguments because the overload does not support named parameters in this library version.
            pdfSignature.Sign(
                1,          // page number (1‑based)
                reason,     // reason
                string.Empty, // contact info
                location,   // location
                true,       // visible flag
                rect,       // signature rectangle
                pkcs7);     // PKCS#7 signature object

            // Save the signed PDF
            pdfSignature.Save(outputPdfPath);
            pdfSignature.Close();

            Console.WriteLine($"PDF signed and saved to '{outputPdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during signing: {ex.Message}");
        }
    }
}
