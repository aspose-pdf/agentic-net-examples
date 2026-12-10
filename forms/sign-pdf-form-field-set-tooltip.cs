// Sign PDF Form Field and Set Tooltip
//
// Loads a PDF, locates a signature form field, sets a tooltip via the AlternateName property,
// applies a PKCS#7 digital signature, and saves the signed document.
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
        const string inputPath = "Contract.pdf";
        const string outputPath = "ContractSignedFinal.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF into an expandable memory stream (required for core signing API)
        byte[] pdfBytes = File.ReadAllBytes(inputPath);
        using (var stream = new MemoryStream())
        {
            stream.Write(pdfBytes, 0, pdfBytes.Length);
            stream.Position = 0;

            // Load the document from the expandable stream
            using (var doc = new Document(stream))
            {
                // Retrieve the signature field named "Signer"
                SignatureField sigField = doc.Form["Signer"] as SignatureField;
                if (sigField == null)
                {
                    Console.Error.WriteLine("Signature field 'Signer' not found.");
                    return;
                }

                // Set tooltip text via AlternateName property
                sigField.AlternateName = "Please sign here";

                // Configure PKCS7 signing parameters (replace with your own certificate path/password)
                var pkcs7 = new PKCS7("mycert.pfx", "password")
                {
                    Reason = "Agreement approval",
                    Location = "New York, USA",
                    ContactInfo = "john.doe@example.com"
                    // You can also set CustomAppearance, TimestampSettings, etc., here if needed.
                };

                // Sign the field – this writes the signed PDF back into the source stream.
                sigField.Sign(pkcs7);
                // Do NOT call doc.Save() after signing; the stream already contains the signed PDF.
            }

            // Write the signed PDF to the output file
            File.WriteAllBytes(outputPath, stream.ToArray());
        }

        Console.WriteLine($"Signed PDF saved to '{outputPath}'.");
    }
}
