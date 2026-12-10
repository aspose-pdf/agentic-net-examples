// Add and Sign a Signature Field in PDF
//
// The example creates a PDF document, adds a signature field named 'Contract', sets a tooltip,
// configures signing parameters using a self‑signed certificate, signs the field, and saves the
// signed PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "ContractSigned.pdf";
        const string pfxPassword = "pass";

        // ---------------------------------------------------------------------
        // 1. Create a self‑signed certificate (used only for demonstration).
        // ---------------------------------------------------------------------
        byte[] pfxBytes;
        using (RSA rsa = RSA.Create(2048))
        {
            var req = new CertificateRequest(
                "CN=Demo Signer",
                rsa,
                HashAlgorithmName.SHA256,
                RSASignaturePadding.Pkcs1);

            using X509Certificate2 cert = req.CreateSelfSigned(
                DateTimeOffset.Now.AddDays(-1),
                DateTimeOffset.Now.AddYears(1));

            pfxBytes = cert.Export(X509ContentType.Pfx, pfxPassword);
        }

        // ---------------------------------------------------------------------
        // 2. Build the PDF and add a signature field.
        // ---------------------------------------------------------------------
        using (Document doc = new Document())
        {
            Page page = doc.Pages.Add();
            var sigRect = new Aspose.Pdf.Rectangle(100, 600, 300, 650);

            var sigField = new SignatureField(page, sigRect)
            {
                PartialName = "Contract"
            };
            // Tooltip is stored in the annotation's Contents entry.
            sigField.Contents = "Sign contract";

            doc.Form.Add(sigField);

            // -----------------------------------------------------------------
            // 3. Prepare signing parameters (ContactInfo, Location, Reason).
            // -----------------------------------------------------------------
            var pkcs7 = new PKCS7(new MemoryStream(pfxBytes), pfxPassword)
            {
                ContactInfo = "contact@example.com",
                Location = "Head Office",
                Reason = "Contract signing"
            };

            // Sign the field – this writes the signed PDF back into the source stream.
            sigField.Sign(pkcs7);

            // Save the signed PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with signed field saved to '{outputPath}'.");
    }
}
