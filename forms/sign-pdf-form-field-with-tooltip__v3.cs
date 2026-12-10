// Sign PDF Form Field and Add Tooltip
//
// Loads a PDF, finds the signature field named 'Signer', sets a tooltip via the AlternateName
// property, applies a PKCS#7 digital signature using a certificate, and saves the signed document.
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
        const string inputPath  = "FormJ.pdf";
        const string outputPath = "FormJSigned.pdf";
        const string certPath   = "certificate.pfx";
        const string certPwd    = "password";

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

        try
        {
            // Load the PDF into an expandable memory stream (required for signing)
            byte[] pdfBytes = File.ReadAllBytes(inputPath);
            using (var expandableStream = new MemoryStream())
            {
                expandableStream.Write(pdfBytes, 0, pdfBytes.Length);
                expandableStream.Position = 0;

                using (Document doc = new Document(expandableStream))
                {
                    // Locate the signature field named "Signer"
                    SignatureField signField = doc.Form["Signer"] as SignatureField;
                    if (signField == null)
                    {
                        Console.Error.WriteLine("Signature field 'Signer' not found.");
                        return;
                    }

                    // Add tooltip via AlternateName
                    signField.AlternateName = "Please sign here";

                    // Create a PKCS#7 signature using the provided certificate
                    PKCS7 pkcs7 = new PKCS7(certPath, certPwd)
                    {
                        Reason      = "Document approval",
                        Location    = "Office",
                        ContactInfo = "signer@example.com"
                    };

                    // Sign the field – this writes the signed PDF back into the source stream
                    signField.Sign(pkcs7);
                }

                // Write the signed PDF bytes to the output file (do NOT call doc.Save after signing)
                File.WriteAllBytes(outputPath, expandableStream.ToArray());
            }

            Console.WriteLine($"Signed PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
