// Sign PDF Signature Field and Add Tooltip
//
// The example loads a PDF, locates the signature field named 'Signer', sets a tooltip via the
// AlternateName property, applies a PKCS#7 digital signature, and saves the signed document.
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
        const string outputPath = "AgreementSigned.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Retrieve the signature field named "Signer"
            SignatureField sigField = doc.Form["Signer"] as SignatureField;
            if (sigField == null)
            {
                Console.Error.WriteLine("Signature field 'Signer' not found.");
                return;
            }

            // Add tooltip via AlternateName property
            sigField.AlternateName = "Signer Signature Field";

            // Create a PKCS7 signature object (replace with your own .pfx file and password)
            var pkcs7 = new PKCS7("cert.pfx", "password")
            {
                Reason = "I agree to the terms.",
                Location = "New York, USA",
                ContactInfo = "signer@example.com"
            };

            // Sign the field using the PKCS7 object
            sigField.Sign(pkcs7);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Signed PDF saved to '{outputPath}'.");
    }
}
