// Extract Certificate from PDF Signature Field
//
// Loads a PDF, locates the first signature form field, extracts the embedded X.509 certificate, and
// saves it as a .cer file.
//
// Aspose.PDF for .NET 26.11.0 example (Signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using System.Security.Cryptography.X509Certificates;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputCerPath = "signature.cer";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(pdfPath))
            {
                // Ensure the document contains form fields
                if (doc.Form == null || doc.Form.Fields == null || doc.Form.Fields.Length == 0)
                {
                    Console.WriteLine("No form fields found in the PDF.");
                    return;
                }

                // Iterate over all form fields to find a SignatureField
                foreach (Field field in doc.Form.Fields)
                {
                    if (field is SignatureField sigField)
                    {
                        // Extract the X.509 certificate from the signature field
                        X509Certificate2 cert = sigField.ExtractCertificateObject();
                        if (cert == null)
                        {
                            Console.WriteLine("Signature does not contain a certificate.");
                            continue;
                        }

                        // Export the certificate as a DER‑encoded .cer file
                        byte[] certBytes = cert.Export(X509ContentType.Cert);
                        File.WriteAllBytes(outputCerPath, certBytes);
                        Console.WriteLine($"Certificate extracted and saved to '{outputCerPath}'.");

                        // Assuming only the first signature is needed
                        break;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
