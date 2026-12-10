// Create PDF with Signature Field and Sign Using In-Memory Certificate
//
// Demonstrates how to generate a PDF, add a signature field named "Approval" with a tooltip, and
// sign it using a self‑signed certificate stored in memory.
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
        const string outputPath = "SignedApproval.pdf";
        const string certificatePassword = "password"; // password for the generated PFX

        // ---------------------------------------------------------------------
        // 1. Create a temporary self‑signed certificate (PFX) in memory.
        // ---------------------------------------------------------------------
        byte[] pfxBytes;
        using (RSA rsa = RSA.Create(2048))
        {
            var req = new CertificateRequest(
                "CN=Aspose Test Signer",
                rsa,
                HashAlgorithmName.SHA256,
                RSASignaturePadding.Pkcs1);

            // Self‑sign the certificate (valid for 1 year).
            using (X509Certificate2 cert = req.CreateSelfSigned(
                DateTimeOffset.UtcNow.AddDays(-1),
                DateTimeOffset.UtcNow.AddYears(1)))
            {
                pfxBytes = cert.Export(X509ContentType.Pfx, certificatePassword);
            }
        }

        // ---------------------------------------------------------------------
        // 2. Build a blank PDF inside an expandable memory stream.
        // ---------------------------------------------------------------------
        using (var ms = new MemoryStream())
        {
            // Create a temporary document and write it to the stream.
            var tempDoc = new Document();
            tempDoc.Pages.Add();
            tempDoc.Save(ms);

            // Re‑open the document from the same expandable stream – required for core signing.
            ms.Position = 0;
            var doc = new Document(ms);

            // -----------------------------------------------------------------
            // 3. Add a signature field named "Approval" with a tooltip.
            // -----------------------------------------------------------------
            Page page = doc.Pages[1];
            var rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);
            var sigField = new SignatureField(page, rect)
            {
                PartialName = "Approval",
                AlternateName = "Sign here" // tooltip equivalent
            };
            doc.Form.Add(sigField, 1);

            // -----------------------------------------------------------------
            // 4. Configure PKCS7 signing parameters using the in‑memory PFX.
            // -----------------------------------------------------------------
            using (var pfxStream = new MemoryStream(pfxBytes))
            {
                var pkcs7 = new PKCS7(pfxStream, certificatePassword)
                {
                    Reason = "Document approval",
                    Location = "Office",
                    ContactInfo = "contact@example.com"
                };

                // -----------------------------------------------------------------
                // 5. Sign the field – the signature is written directly into the source stream.
                // -----------------------------------------------------------------
                sigField.Sign(pkcs7);
            }

            // -----------------------------------------------------------------
            // 6. Persist the signed PDF to disk. No additional doc.Save() call – that would corrupt the signature.
            // -----------------------------------------------------------------
            File.WriteAllBytes(outputPath, ms.ToArray());
        }

        Console.WriteLine($"Signed PDF saved to '{outputPath}'.");
    }
}
