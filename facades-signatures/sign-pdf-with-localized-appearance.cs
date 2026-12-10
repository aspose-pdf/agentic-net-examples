// Sign PDF with Localized Appearance Using PdfFileSignature
//
// Demonstrates loading a PDF, creating a PKCS7 signature with German culture for custom appearance,
// applying a visible signature via PdfFileSignature, and saving the signed document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Globalization;
using System.Drawing;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "signed_output.pdf";
        const string certPath = "certificate.pfx";
        const string certPassword = "certPassword";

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

        // Create PKCS7 signature object directly from the PFX file
        var pkcs7 = new PKCS7(certPath, certPassword)
        {
            Reason = "Dokument signiert",
            Location = "Berlin",
            ContactInfo = "kontakt@example.com",
            CustomAppearance = new SignatureCustomAppearance
            {
                Culture = new CultureInfo("de-DE")
                // additional appearance settings can be added here
            }
        };

        // Initialize the facade and bind the source PDF
        var pdfSignature = new PdfFileSignature();
        pdfSignature.BindPdf(inputPdfPath);

        // Define a visible rectangle for the signature (optional)
        var rect = new Rectangle(100, 100, 200, 50); // x, y, width, height

        // Sign the document – page 1, visible appearance
        pdfSignature.Sign(1, pkcs7.Reason, pkcs7.ContactInfo, pkcs7.Location, true, rect, pkcs7);

        // Save the signed PDF
        pdfSignature.Save(outputPdfPath);
        pdfSignature.Close();

        Console.WriteLine($"PDF signed successfully and saved to '{outputPdfPath}'.");
    }
}
