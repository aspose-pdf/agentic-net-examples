// Create and Sign PDF with a Signature Field
//
// Demonstrates how to create a new PDF, add a signature field named 'Approval', generate a
// self‑signed certificate in memory, and apply a PKCS#7 digital signature using Aspose.Pdf.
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
        const string outputPath = "SignedDocument.pdf";
        const string pfxPassword = "pass";

        // Generate a temporary self‑signed certificate (in‑memory PFX)
        byte[] pfxBytes = GenerateSelfSignedPfx(pfxPassword);

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a blank page to host the signature field
            Page page = doc.Pages.Add();

            // Define the signature field rectangle (lower‑left x, lower‑left y, upper‑right x, upper‑right y)
            Rectangle rect = new Rectangle(100, 500, 300, 550);

            // Create a signature field named 'Approval' and place it on the page
            SignatureField sigField = new SignatureField(page, rect)
            {
                PartialName = "Approval"
            };

            // Add the signature field to the document's form collection
            doc.Form.Add(sigField, 1);

            // Prepare the PKCS#7 signature object using the in‑memory PFX
            using (var pfxStream = new MemoryStream(pfxBytes))
            {
                PKCS7 pkcs7 = new PKCS7(pfxStream, pfxPassword)
                {
                    Reason = "Document approved",
                    Location = "New York",
                    ContactInfo = "john.doe@example.com"
                };

                // Sign the field
                sigField.Sign(pkcs7);
            }

            // Save the signed PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Signed PDF saved to '{outputPath}'.");
    }

    // Generates a self‑signed certificate and returns it as a PFX byte array.
    private static byte[] GenerateSelfSignedPfx(string password)
    {
        using (RSA rsa = RSA.Create(2048))
        {
            var req = new CertificateRequest(
                "CN=Test Signer",
                rsa,
                HashAlgorithmName.SHA256,
                RSASignaturePadding.Pkcs1);

            // Add basic constraints (self‑signed)
            req.CertificateExtensions.Add(
                new X509BasicConstraintsExtension(true, false, 0, true));

            // Add key usage flags
            req.CertificateExtensions.Add(
                new X509KeyUsageExtension(
                    X509KeyUsageFlags.DigitalSignature | X509KeyUsageFlags.KeyEncipherment,
                    true));

            // Add Subject Key Identifier
            req.CertificateExtensions.Add(
                new X509SubjectKeyIdentifierExtension(req.PublicKey, false));

            using X509Certificate2 cert = req.CreateSelfSigned(
                DateTimeOffset.UtcNow.AddDays(-1),
                DateTimeOffset.UtcNow.AddYears(1));

            // Export the certificate (including the private key) as a PFX byte array
            return cert.Export(X509ContentType.Pfx, password);
        }
    }
}