// ECDSA Signature on PDF Page 5
//
// Demonstrates loading a PDF, creating an ECDSA PKCS#7 signature, placing a visible signature field
// on page 5, signing it, and saving the signed document.
//
// Aspose.PDF for .NET 26.11.0 example (Signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPdfPath  = "input.pdf";
        const string outputPdfPath = "signed_output.pdf";
        const string certPath      = "ec_certificate.pfx";   // PFX containing ECDSA private key
        const string certPassword  = "certPassword";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(certPath))
        {
            Console.Error.WriteLine($"Certificate file not found: {certPath}");
            return;
        }

        // Load the PDF into an expandable memory stream (required for core signing API)
        using (var sourceStream = new MemoryStream())
        {
            using (var fileStream = File.OpenRead(inputPdfPath))
            {
                fileStream.CopyTo(sourceStream);
            }
            sourceStream.Position = 0;

            // Load the document from the expandable stream
            using (Document pdfDoc = new Document(sourceStream))
            {
                // Load the ECDSA certificate directly – X509CertificateLoader does not exist in the core API
                using (X509Certificate2 ecCert = new X509Certificate2(certPath, certPassword))
                {
                    // Create a visible signature field on page 5 (page numbers are 1‑based)
                    var sigRect = new Aspose.Pdf.Rectangle(100, 100, 300, 150); // llx, lly, urx, ury in points
                    var sigField = new SignatureField(pdfDoc.Pages[5], sigRect)
                    {
                        PartialName = "Signature5"
                    };
                    pdfDoc.Form.Add(sigField, 5);

                    // Prepare PKCS#7 signature object (core API) and set appearance properties
                    var pkcs7 = new PKCS7(certPath, certPassword)
                    {
                        Reason      = "Document approval",
                        Location    = "Location",
                        ContactInfo = "contact@example.com"
                    };

                    // Sign the field – this writes the signed PDF back into the source stream
                    sigField.Sign(pkcs7);
                }
            }

            // Write the signed PDF bytes to the output file (do NOT call Document.Save after signing)
            File.WriteAllBytes(outputPdfPath, sourceStream.ToArray());
        }

        Console.WriteLine($"Signed PDF saved to '{outputPdfPath}'.");
    }
}
