// Sign PDF with PdfFileSignature and PKCS#1
//
// Demonstrates adding a signature field, binding the PDF to PdfFileSignature, creating a PKCS#1
// signature using an X509 certificate, and saving the signed document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Security;
using System.Security.Cryptography.X509Certificates;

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

        // Load the certificate using the non‑obsolete X509CertificateLoader API.
        // LoadPkcs12 expects the raw certificate bytes, not a file path.
        byte[] certBytes = File.ReadAllBytes(certPath);
        X509Certificate2 cert = X509CertificateLoader.LoadPkcs12(certBytes, certPassword);

        // ---------------------------------------------------------------------
        // 1. Add a signature field to the PDF (using Document.Form API)
        // ---------------------------------------------------------------------
        Document doc = new Document(inputPath);
        // Rectangle: lower‑left (100,100), upper‑right (250,150) → 150×50 points
        Rectangle rect = new Rectangle(100, 100, 250, 150);
        SignatureField sigField = new SignatureField(doc.Pages[1], rect)
        {
            PartialName = "Signature1"
        };
        // Add the field to the form on page 1 (page index is 1‑based)
        doc.Form.Add(sigField, 1);

        // Save the intermediate PDF (with the empty signature field) to a memory stream
        using (MemoryStream pdfStream = new MemoryStream())
        {
            doc.Save(pdfStream);
            pdfStream.Position = 0;

            // -----------------------------------------------------------------
            // 2. Bind the PDF stream to PdfFileSignature and apply the digital sign
            // -----------------------------------------------------------------
            PdfFileSignature pdfSignature = new PdfFileSignature();
            pdfSignature.BindPdf(pdfStream);

            // Use ExternalSignature (recommended) – it internally creates a PKCS#1 signature
            ExternalSignature externalSignature = new ExternalSignature(cert);

            // Sign the field we added earlier (field name, not page number)
            pdfSignature.Sign("Signature1", externalSignature);

            // -----------------------------------------------------------------
            // 3. Save the signed PDF to the final output file
            // -----------------------------------------------------------------
            pdfSignature.Save(outputPath);
        }

        Console.WriteLine($"Signed PDF saved to '{outputPath}'.");
    }
}
