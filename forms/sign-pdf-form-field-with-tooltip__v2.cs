// Sign PDF Form Field with PKCS7 and Tooltip
//
// Loads a PDF, locates a signature form field, adds a tooltip via the AlternateName property,
// applies a PKCS#7 digital signature using a certificate, and saves the signed document.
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
        const string inputPath = "FormF.pdf";
        const string outputPath = "FormFSigned.pdf";
        const string pfxPath = "certificate.pfx"; // path to signing certificate (PKCS#12)
        const string pfxPassword = "password";   // password for the certificate

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }
        if (!File.Exists(pfxPath))
        {
            Console.Error.WriteLine($"Signing certificate not found: {pfxPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Retrieve the signature field named "Signer"
                SignatureField signerField = doc.Form["Signer"] as SignatureField;
                if (signerField == null)
                {
                    Console.Error.WriteLine("Signature field 'Signer' not found.");
                    return;
                }

                // Add tooltip via AlternateName
                signerField.AlternateName = "Signer - Click to sign";

                // Create a PKCS7 signature object and set signing parameters
                PKCS7 pkcs7 = new PKCS7(pfxPath, pfxPassword)
                {
                    Reason = "Approved",
                    Location = "New York, USA",
                    ContactInfo = "john.doe@example.com"
                };

                // Sign the field with the PKCS7 object
                signerField.Sign(pkcs7);

                // Save the updated PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Signed PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
