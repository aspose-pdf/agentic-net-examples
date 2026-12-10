// Create PDF with a Digital Signature Field and Sign It
//
// Demonstrates how to generate a PDF, add a signature field, configure PKCS#7 signing using a
// self‑signed certificate, and save the signed document.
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
        const string outputPath = "ApprovedDocument.pdf";

        // -----------------------------------------------------------------
        // 1) Create a temporary self‑signed certificate (PFX) for signing.
        // -----------------------------------------------------------------
        string certPath = Path.Combine(Path.GetTempPath(), "tempCert.pfx");
        const string certPassword = "tempPass";
        if (!File.Exists(certPath))
        {
            using (RSA rsa = RSA.Create(2048))
            {
                var req = new CertificateRequest(
                    "CN=Aspose Test Signer",
                    rsa,
                    HashAlgorithmName.SHA256,
                    RSASignaturePadding.Pkcs1);

                // Basic constraints – self‑signed root.
                req.CertificateExtensions.Add(
                    new X509BasicConstraintsExtension(true, false, 0, true));
                // Key usage.
                req.CertificateExtensions.Add(
                    new X509KeyUsageExtension(
                        X509KeyUsageFlags.DigitalSignature | X509KeyUsageFlags.KeyEncipherment,
                        true));

                using (X509Certificate2 cert = req.CreateSelfSigned(
                    DateTimeOffset.UtcNow.AddDays(-1),
                    DateTimeOffset.UtcNow.AddYears(1)))
                {
                    byte[] pfxBytes = cert.Export(X509ContentType.Pfx, certPassword);
                    File.WriteAllBytes(certPath, pfxBytes);
                }
            }
        }

        // -----------------------------------------------------------------
        // 2) Create a new PDF document and add a signature field.
        // -----------------------------------------------------------------
        using (Document doc = new Document())
        {
            Page page = doc.Pages.Add();
            // Rectangle: lower‑left X/Y, upper‑right X/Y
            Rectangle sigRect = new Rectangle(100, 500, 300, 550);

            SignatureField sigField = new SignatureField(page, sigRect)
            {
                PartialName = "ApprovalSignature",
                // Tooltip – mapped to AlternateName in Aspose.Pdf.Forms
                AlternateName = "Sign here"
            };

            // Add the field to the AcroForm (page numbers are 1‑based).
            doc.Form.Add(sigField, page.Number);

            // -----------------------------------------------------------------
            // 3) Configure signing parameters (PKCS7) and sign the field.
            // -----------------------------------------------------------------
            var pkcs7 = new PKCS7(certPath, certPassword)
            {
                Reason = "Document approval",
                Location = "Company Headquarters",
                ContactInfo = "contact@example.com"
            };

            // Sign the field. The signature is written into the document's stream.
            sigField.Sign(pkcs7);

            // -----------------------------------------------------------------
            // 4) Save the signed PDF.
            // -----------------------------------------------------------------
            doc.Save(outputPath);
        }

        // Clean up the temporary certificate file.
        try { File.Delete(certPath); } catch { /* ignore */ }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
