// Sign PDF with Custom Font Appearance
//
// Demonstrates loading a PDF, binding it with PdfFileSignature, configuring a PKCS7 digital
// signature with a custom visual appearance that uses a specific font family, and saving the signed
// document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // needed for System.Drawing.Color and Rectangle
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms; // PKCS7, SignatureCustomAppearance

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "signed.pdf";
        const string fontFamily = "Arial"; // desired font family for the signature appearance
        const string certPath = "certificate.pfx"; // path to your signing certificate (PFX)
        const string certPassword = "password";   // password for the PFX file

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }
        if (!File.Exists(certPath))
        {
            Console.Error.WriteLine($"Certificate not found: {certPath}");
            return;
        }

        try
        {
            // Initialize the PdfFileSignature facade and bind the source PDF
            var pdfSigner = new PdfFileSignature();
            pdfSigner.BindPdf(inputPath);

            // Create a PKCS7 signature object (the actual digital signature)
            var pkcs7 = new PKCS7(certPath, certPassword)
            {
                Reason = "Document approval",
                Location = "Office",
                ContactInfo = "contact@example.com",
                // Configure custom visual appearance
                CustomAppearance = new SignatureCustomAppearance
                {
                    FontFamilyName = fontFamily,
                    FontSize = 12,
                    // ForegroundColor expects Aspose.Pdf.Color, not System.Drawing.Color
                    ForegroundColor = Aspose.Pdf.Color.Black
                }
            };

            // Define where the visible signature will be placed (page 1, coordinates in points)
            // PdfFileSignature.Sign expects System.Drawing.Rectangle, not Aspose.Pdf.Rectangle.
            var rect = new System.Drawing.Rectangle(100, 100, 200, 50);

            // Sign the PDF. The overload writes the signature into the bound document.
            // Parameters: pageNumber, reason, contactInfo, location, visible, rectangle, signatureObject
            pdfSigner.Sign(1, pkcs7.Reason, pkcs7.ContactInfo, pkcs7.Location, true, rect, pkcs7);

            // Save the signed PDF to the output path
            pdfSigner.Save(outputPath);
            pdfSigner.Close();

            Console.WriteLine($"PDF signed successfully and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
