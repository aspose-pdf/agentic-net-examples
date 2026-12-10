// Sign PDF with PKCS7 using Aspose.Pdf
//
// Demonstrates loading a PDF, creating a temporary self‑signed certificate, adding an invisible
// signature field, signing the document with PKCS7, and saving the signed PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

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
        const string inputPath = "input.pdf";
        const string outputPath = "signed_output.pdf";
        const string tempPfxPath = "temp_cert.pfx";
        const string tempPfxPassword = "temp";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // ---------------------------------------------------------------------
        // Create a temporary self‑signed certificate (required by PKCS7)
        // ---------------------------------------------------------------------
        using (RSA rsa = RSA.Create(2048))
        {
            var req = new CertificateRequest(
                "CN=Temporary Signer",
                rsa,
                HashAlgorithmName.SHA256,
                RSASignaturePadding.Pkcs1);

            using X509Certificate2 cert = req.CreateSelfSigned(
                DateTimeOffset.Now.AddDays(-1),
                DateTimeOffset.Now.AddYears(1));

            // Export to a PFX file – the PKCS7 class works with a file path.
            File.WriteAllBytes(tempPfxPath, cert.Export(X509ContentType.Pfx, tempPfxPassword));
        }

        // Load the PDF document.
        using (Document doc = new Document(inputPath))
        {
            // Prepare the PKCS7 signature object using the temporary certificate.
            var pkcs7 = new PKCS7(tempPfxPath, tempPfxPassword)
            {
                Reason = string.Empty,
                Location = string.Empty,
                ContactInfo = string.Empty
            };

            // Add an invisible signature field on the first page.
            // A zero‑size rectangle makes the appearance invisible.
            var rect = new Aspose.Pdf.Rectangle(0, 0, 0, 0);
            var sigField = new SignatureField(doc.Pages[1], rect)
            {
                Name = "Signature1"
            };
            doc.Form.Add(sigField);

            // Sign the field with the PKCS7 object.
            sigField.Sign(pkcs7);

            // Persist the signed PDF.
            doc.Save(outputPath);
        }

        // Clean up the temporary certificate file.
        try { File.Delete(tempPfxPath); } catch { /* ignore */ }

        Console.WriteLine($"Signed PDF saved to '{outputPath}'.");
    }
}
