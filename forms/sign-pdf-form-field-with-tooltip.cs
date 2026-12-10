// Add Tooltip and Sign PDF Signature Field
//
// The example loads a PDF, finds a signature form field named 'Signer', sets a tooltip via the
// AlternateName property, applies a PKCS#7 digital signature using a PFX certificate, and saves the
// signed document.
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
        const string inputPath = "ContractTemplate.pdf";
        const string outputPath = "ContractSignedFinal.pdf";
        const string pfxPath = "signer.pfx"; // path to a PKCS#12 certificate file
        const string pfxPassword = "password"; // certificate password

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Locate the signature field named "Signer"
                SignatureField signerField = null;
                foreach (var field in doc.Form.Fields)
                {
                    if (field is SignatureField sig && sig.PartialName == "Signer")
                    {
                        signerField = sig;
                        break;
                    }
                }

                if (signerField == null)
                {
                    Console.Error.WriteLine("Signature field 'Signer' not found.");
                }
                else
                {
                    // Add tooltip via AlternateName
                    signerField.AlternateName = "Please sign here";

                    // Set signing parameters using PKCS7 and sign the field
                    var pkcs7 = new PKCS7(pfxPath, pfxPassword)
                    {
                        Reason = "Agreement approval",
                        Location = "New York, USA",
                        ContactInfo = "signer@example.com",
                        // Optional: customize appearance (font size, background, etc.)
                        CustomAppearance = new SignatureCustomAppearance
                        {
                            FontSize = 8,
                            ShowContactInfo = true
                        }
                    };

                    // Sign the field (this creates the signature dictionary inside the PDF)
                    signerField.Sign(pkcs7);
                }

                // Save the modified PDF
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
