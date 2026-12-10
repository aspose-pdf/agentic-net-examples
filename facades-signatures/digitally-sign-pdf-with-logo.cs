// Digitally Sign PDF with Visual Logo using PdfFileSignature
//
// Shows how to bind a PDF, set a logo image as the signature appearance, configure a PKCS#7 digital
// signature, and save the signed document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using Aspose.Pdf.Facades;          // PdfFileSignature facade
using Aspose.Pdf.Forms;            // PKCS7 and SignatureCustomAppearance

class Program
{
    static void Main()
    {
        const string sourcePdf   = "input.pdf";          // PDF to be signed
        const string signedPdf   = "signed_output.pdf";  // Resulting signed PDF
        const string logoImage   = "logo.png";           // Image for signature appearance
        const string certPath    = "certificate.pfx";    // PKCS#7 certificate file
        const string certPassword = "certPassword";      // Certificate password

        // Verify required files exist before proceeding
        if (!File.Exists(sourcePdf))
        {
            Console.Error.WriteLine($"Source PDF not found: {sourcePdf}");
            return;
        }
        if (!File.Exists(logoImage))
        {
            Console.Error.WriteLine($"Logo image not found: {logoImage}");
            return;
        }
        if (!File.Exists(certPath))
        {
            Console.Error.WriteLine($"Certificate file not found: {certPath}");
            return;
        }

        // Bind the PDF document to the signature facade
        using (PdfFileSignature pdfSignature = new PdfFileSignature())
        {
            pdfSignature.BindPdf(sourcePdf);

            // Create the PKCS#7 signature object (concrete, not abstract Signature)
            PKCS7 pkcs7 = new PKCS7(certPath, certPassword)
            {
                Reason = "Document approval",
                Location = "New York, USA",
                ContactInfo = "contact@example.com"
            };

            // Configure visual appearance – the image itself is set on the facade,
            // while other appearance options are set on the PKCS7.CustomAppearance.
            pkcs7.CustomAppearance = new SignatureCustomAppearance
            {
                IsForegroundImage = true,          // draw the image in front of the background
                FontFamilyName = "Arial",
                FontSize = 9,
                ShowLocation = false,
                ShowReason = false,
                BackgroundColor = Aspose.Pdf.Color.FromArgb(60, 240, 240, 255)
            };

            // Assign the logo image that will be shown in the signature field
            pdfSignature.SignatureAppearance = logoImage;

            // Define the rectangle (x, y, width, height) where the visible signature will be placed
            // System.Drawing.Rectangle uses (x, y, width, height)
            Rectangle signatureRect = new Rectangle(100, 100, 200, 50);

            // Sign the first page (page numbers are 1‑based). The overload used:
            // Sign(int pageNumber, bool visible, Rectangle rect, Signature signature)
            pdfSignature.Sign(1, true, signatureRect, pkcs7);

            // Save the signed PDF
            pdfSignature.Save(signedPdf);
        }

        Console.WriteLine($"PDF signed successfully and saved to '{signedPdf}'.");
    }
}
