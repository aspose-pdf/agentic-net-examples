// Sign PDF Signature Field and Add Tooltip
//
// Loads a PDF, locates a signature field named 'Signer', sets a tooltip via the AlternateName
// property, applies a PKCS#7 digital signature, and saves the signed document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "Agreement.pdf";
        const string outputPath = "AgreementSignedUpdated.pdf";
        const string certPath = "cert.pfx";          // path to signing certificate
        const string certPwd = "password";          // certificate password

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

        // Load the PDF into an expandable memory stream – required for core signing API
        byte[] pdfBytes = File.ReadAllBytes(inputPath);
        using (var stream = new MemoryStream())
        {
            stream.Write(pdfBytes, 0, pdfBytes.Length);
            stream.Position = 0;

            // Open the document from the stream
            using (var doc = new Document(stream))
            {
                // Retrieve the signature field named "Signer"
                if (!(doc.Form["Signer"] is SignatureField sigField))
                {
                    Console.Error.WriteLine("Signature field 'Signer' not found.");
                    return;
                }

                // Set tooltip (alternate name) for the signature field
                sigField.AlternateName = "Click to sign the agreement";

                // Prepare the PKCS7 digital signature
                var pkcs7 = new PKCS7(certPath, certPwd)
                {
                    Reason = "I agree to the terms",
                    Location = "New York, USA",
                    ContactInfo = "signer@example.com",
                    // Optional custom appearance settings
                    CustomAppearance = new SignatureCustomAppearance
                    {
                        FontSize = 9,
                        ShowContactInfo = true
                    }
                };

                // Sign the field – this writes the signed PDF back into the same stream
                sigField.Sign(pkcs7);
            }

            // Write the signed PDF to the output file (no additional doc.Save call)
            File.WriteAllBytes(outputPath, stream.ToArray());
        }

        Console.WriteLine($"Signed PDF saved to '{outputPath}'.");
    }
}
