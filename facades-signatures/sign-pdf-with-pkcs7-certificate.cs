// Sign PDF with PKCS#7 Certificate using Aspose.Pdf
//
// Demonstrates loading a PDF, adding a signature field, applying a PKCS#7 digital signature from a
// PFX certificate, and saving the signed document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "signed_output.pdf";
        const string certPath = "certificate.pfx";
        const string certPassword = "pfxPassword";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        if (!File.Exists(certPath))
        {
            Console.Error.WriteLine($"Certificate file not found: {certPath}");
            return;
        }

        try
        {
            // Load the PDF document
            Document doc = new Document(inputPdf);

            // Create a signature field on the first page (pages are 1‑based in Aspose.Pdf)
            SignatureField sigField = new SignatureField(
                doc.Pages[1],
                new Aspose.Pdf.Rectangle(100, 100, 250, 150))
            {
                Name = "Signature1"
            };

            // Add the field to the document's form collection
            doc.Form.Add(sigField);

            // Create a PKCS#7 signature object from the PFX file
            PKCS7 pkcs7 = new PKCS7(certPath, certPassword)
            {
                Reason = "Document approval",
                Location = "My Office"
            };

            // Apply the digital signature to the field
            sigField.Sign(pkcs7);

            // Save the signed PDF
            doc.Save(outputPdf);

            Console.WriteLine($"Signed PDF saved to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during signing: {ex.Message}");
        }
    }
}
