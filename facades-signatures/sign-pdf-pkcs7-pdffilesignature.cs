// Sign PDF with PKCS#7 using PdfFileSignature
//
// Demonstrates loading a certificate, configuring a PKCS#7 signature with custom appearance,
// binding a PDF, signing the first page, and saving the signed document using Aspose.Pdf facades.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms; // PKCS7, SignatureCustomAppearance

// Alias the System.Drawing types that are required by the facade API to avoid ambiguity with Aspose.Pdf types.
using DrawingRectangle = System.Drawing.Rectangle;
using AsposeColor = Aspose.Pdf.Color;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "signed.pdf";
        const string certificatePath = "cert.pfx";
        const string certificatePassword = "password";

        // Verify required files exist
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

        // Load the certificate – Aspose.Pdf's X509CertificateLoader expects a byte[]
        byte[] certBytes = File.ReadAllBytes(certificatePath);
        X509Certificate2 cert = X509CertificateLoader.LoadPkcs12(certBytes, certificatePassword);

        // Create a PKCS#7 signature object using the file‑based overload.
        var pkcs7 = new PKCS7(certificatePath, certificatePassword)
        {
            Reason = "Document approved",
            Location = "Head Office",
            ContactInfo = "admin@example.com",
            CustomAppearance = new SignatureCustomAppearance
            {
                FontSize = 8,
                ShowLocation = true,
                ShowContactInfo = true,
                BackgroundColor = AsposeColor.FromArgb(200, 173, 216, 230) // light semi‑transparent background
            }
        };

        // Initialize the PDF signer (facade API)
        var pdfSigner = new PdfFileSignature();
        pdfSigner.BindPdf(inputPdfPath);

        // Define the rectangle where the visible signature will be placed on page 1.
        var signatureRect = new DrawingRectangle(100, 100, 100, 50);

        // Sign page 1. Use the positional overload – there is no named argument "pageNumber".
        pdfSigner.Sign(
            1,                                 // page (1‑based)
            pkcs7.Reason,                      // reason
            pkcs7.ContactInfo,                 // contact info
            pkcs7.Location,                    // location
            true,                              // visible flag
            signatureRect,                     // rectangle
            pkcs7);                            // signature object

        // Save the signed PDF
        pdfSigner.Save(outputPdfPath);
        pdfSigner.Close();

        Console.WriteLine($"Signed PDF saved to '{outputPdfPath}'.");
    }
}
