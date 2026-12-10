// Sign PDF with Custom Visual Appearance
//
// Demonstrates loading a PDF, creating a PKCS#7 signature with a certificate, customizing the
// visual appearance of the signature field, applying the signature, and saving the signed document
// using Aspose.Pdf facades.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "signed_output.pdf";
        const string certPath = "certificate.pfx";
        const string certPassword = "password";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }
        if (!File.Exists(certPath))
        {
            Console.Error.WriteLine($"Certificate file not found: {certPath}");
            return;
        }

        // Load the signing certificate (warning SYSLIB0057 can be ignored or handled via X509CertificateLoader)
        X509Certificate2 certificate = new X509Certificate2(certPath, certPassword);

        // Create PKCS#7 signature object using the PFX file (Aspose.Pdf expects a PFX path/password)
        PKCS7 pkcs7 = new PKCS7(certPath, certPassword);

        // Set signature properties (these belong to PKCS7, not to CustomAppearance)
        pkcs7.Reason = "Approved";
        pkcs7.Location = "New York, USA";
        pkcs7.ContactInfo = "contact@example.com";

        // Optional: customize visual appearance of the signature
        pkcs7.CustomAppearance = new SignatureCustomAppearance
        {
            // Example customisation – you can adjust as needed
            FontSize = 8,
            ShowContactInfo = false,
            ShowReason = true,
            ShowLocation = true,
            BackgroundColor = Aspose.Pdf.Color.FromArgb(128, 200, 200, 200), // semi‑transparent gray
            ForegroundColor = Aspose.Pdf.Color.Black
        };

        // Load the PDF document
        Document doc = new Document(inputPdf);

        // Define a visible signature field (page index is 1‑based for the constructor)
        Rectangle rect = new Rectangle(100, 100, 300, 150); // left, bottom, width, height
        SignatureField signatureField = new SignatureField(doc.Pages[1], rect)
        {
            Name = "Signature1"
        };
        // Add the field to the form (page index is 1‑based here as well)
        doc.Form.Add(signatureField, 1);

        // Sign the field
        signatureField.Sign(pkcs7);

        // Save the signed PDF
        doc.Save(outputPdf);

        Console.WriteLine($"PDF signed and saved to '{outputPdf}'.");
    }
}
