// Sign PDF with Custom Labels, Font, and Culture
//
// Demonstrates loading a PDF, creating a PKCS7 digital signature with custom appearance settings
// (labels, font, culture), applying the signature to a visible rectangle, and saving the signed
// document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Globalization;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms;          // PKCS7, SignatureCustomAppearance
using Aspose.Pdf.Text;           // FontRepository (optional)

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "signed_output.pdf";
        const string certPath = "certificate.pfx";
        const string certPassword = "password";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }
        if (!File.Exists(certPath))
        {
            Console.Error.WriteLine($"Certificate file not found: {certPath}");
            return;
        }

        // Optional: ensure the required font is available for the appearance
        // (if the PDF is later converted to PDF/A, missing fonts are substituted).
        FontRepository.Substitutions.Add(new SimpleFontSubstitution("MissingFont", "Arial"));

        // Create the PKCS7 signature object (holds the certificate and appearance settings)
        var pkcs7 = new PKCS7(certPath, certPassword)
        {
            Reason = "Document approval",
            Location = "New York, USA",
            ContactInfo = "", // empty to suppress contact info text
            CustomAppearance = new SignatureCustomAppearance
            {
                // Custom labels – replace the default "Digitally signed by" and date caption
                DigitalSignedLabel = "Signed by:",
                DateSignedAtLabel = "Date:",
                // Font settings
                FontFamilyName = "Arial",
                FontSize = 12,
                // Culture for date formatting (e.g., month names, AM/PM)
                Culture = new CultureInfo("en-US"),
                // Optional visual tweaks
                ShowLocation = false,
                ShowContactInfo = false,
                ShowReason = false,
                // Background/foreground colors can be set if desired
                // BackgroundColor = Color.FromArgb(50, 255, 255, 255),
                // ForegroundColor = Color.Black
            }
        };

        // Load the PDF and apply the signature
        var signer = new PdfFileSignature();
        signer.BindPdf(inputPath);

        // Define a visible rectangle for the signature (page 1, top‑right corner).
        // Adjust X/Y/Width/Height as needed for your document.
        var rect = new System.Drawing.Rectangle(400, 50, 180, 60);

        // Sign the document. The overload parameters are:
        //   pageNumber, reason, contact, location, visible, rectangle, signatureObject
        signer.Sign(1, pkcs7.Reason, pkcs7.ContactInfo, pkcs7.Location, true, rect, pkcs7);

        // Save the signed PDF
        signer.Save(outputPath);
        signer.Close();

        Console.WriteLine($"Signed PDF saved to '{outputPath}'.");
    }
}
