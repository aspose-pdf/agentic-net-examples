// Sign PDF with ECDSA (SHA‑256) using Aspose.Pdf
//
// Creates a self‑signed ECDSA certificate, adds a signature field to page 1 of a PDF, signs it with
// a PKCS#7 wrapper using SHA‑256, and saves the signed document.
//
// Aspose.PDF for .NET 26.11.0 example (Signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Aspose.Pdf;
using Aspose.Pdf.Forms; // SignatureField, PKCS7, SignatureCustomAppearance

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "signed_output.pdf";
        const string pfxPath    = "temp_signer.pfx";
        const string pfxPassword = "pfxPass";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // ---------------------------------------------------------------------
        // 1. Create a self‑signed ECDSA certificate (SHA‑256) and export it as PFX
        // ---------------------------------------------------------------------
        using (ECDsa ecdsa = ECDsa.Create(ECCurve.NamedCurves.nistP256))
        {
            var certRequest = new CertificateRequest(
                "cn=AsposePdfSignature",
                ecdsa,
                HashAlgorithmName.SHA256);

            using (X509Certificate2 cert = certRequest.CreateSelfSigned(
                DateTimeOffset.UtcNow.AddDays(-1),
                DateTimeOffset.UtcNow.AddYears(1)))
            {
                // Export the certificate (including the private key) to a temporary PFX file
                byte[] pfxBytes = cert.Export(X509ContentType.Pfx, pfxPassword);
                File.WriteAllBytes(pfxPath, pfxBytes);
            }
        }

        // ---------------------------------------------------------------
        // 2. Load the PDF into an expandable stream (required for signing)
        // ---------------------------------------------------------------
        byte[] pdfBytes = File.ReadAllBytes(inputPath);
        using (var expandableStream = new MemoryStream())
        {
            expandableStream.Write(pdfBytes, 0, pdfBytes.Length);
            expandableStream.Position = 0;
            using (var doc = new Document(expandableStream))
            {
                // -----------------------------------------------------------
                // 3. Create a signature field on page 1 (coordinates are in points)
                // -----------------------------------------------------------
                var rect = new Rectangle(100, 100, 300, 150); // lower‑left X, Y, upper‑right X, Y
                var sigField = new SignatureField(doc.Pages[1], rect)
                {
                    PartialName = "Signature1"
                };
                // Add the field to the form (page index is 1‑based)
                doc.Form.Add(sigField, 1);

                // -----------------------------------------------------------
                // 4. Sign the field with the ECDSA certificate (PKCS7 wrapper)
                // -----------------------------------------------------------
                var pkcs7 = new PKCS7(pfxPath, pfxPassword)
                {
                    Reason = "Document signed with ECDSA (SHA‑256)",
                    Location = "Local Machine",
                    ContactInfo = "",
                    // Optional: customise the visual appearance of the signature
                    CustomAppearance = new SignatureCustomAppearance
                    {
                        FontSize = 9,
                        ShowContactInfo = false,
                        ShowLocation = true,
                        ShowReason = true,
                        DigitalSignedLabel = "Signed by"
                    }
                };

                // Perform the signing – this writes the signed PDF back into the stream
                sigField.Sign(pkcs7);

                // -----------------------------------------------------------
                // 5. Persist the signed PDF to the output file
                // -----------------------------------------------------------
                File.WriteAllBytes(outputPath, expandableStream.ToArray());
            }
        }

        // Clean up the temporary PFX file
        if (File.Exists(pfxPath))
        {
            File.Delete(pfxPath);
        }

        Console.WriteLine($"Signed PDF saved to '{outputPath}'.");
    }
}
