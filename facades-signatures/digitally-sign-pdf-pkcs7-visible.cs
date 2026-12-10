// Digitally Sign PDF with Visible PKCS#7 Signature
//
// Demonstrates loading a PDF, creating a visible PKCS#7 digital signature using a PFX certificate,
// and saving the signed document with Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using System.Security.Cryptography.X509Certificates;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms; // required for PKCS7 and related signing classes

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "signed_output.pdf";
        const string certPath = "certificate.pfx";
        const string certPassword = "certPassword";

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

        // Load the certificate (optional – only needed if you want to inspect it).
        // The X509Certificate2 instance is not passed to Aspose; the PKCS7 class works with the file path.
        X509Certificate2 certificate = X509CertificateLoader.LoadPkcs12FromFile(certPath, certPassword);

        // Create the PKCS#7 signature object expected by Aspose.Pdf.Facades.
        PKCS7 pkcs7 = new PKCS7(certPath, certPassword)
        {
            Reason = "Document signed",
            Location = "Office",
            ContactInfo = "signer@example.com"
        };

        // Initialise the PdfFileSignature facade (it does NOT implement IDisposable).
        PdfFileSignature pdfSigner = new PdfFileSignature();
        pdfSigner.BindPdf(inputPdf);

        // Define the visible signature rectangle (x, y, width, height) on page 1.
        // System.Drawing.Rectangle is required – Aspose.Pdf.Rectangle will cause overload mismatches.
        System.Drawing.Rectangle signatureRect = new System.Drawing.Rectangle(200, 200, 100, 100);

        // Use the overload that accepts (int pageNumber, bool visible, System.Drawing.Rectangle rect, PKCS7 signature).
        pdfSigner.Sign(1, true, signatureRect, pkcs7);

        // Save the signed PDF to the desired output path.
        pdfSigner.Save(outputPdf);

        Console.WriteLine($"Signed PDF saved to '{outputPdf}'.");
    }
}
