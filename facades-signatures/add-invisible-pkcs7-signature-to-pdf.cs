// Add Invisible PKCS#7 Signature to PDF
//
// Demonstrates how to create an invisible signature field, apply a PKCS#7 signature from a .pfx
// certificate, and save the signed PDF using Aspose.Pdf.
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
        const string inputPdf = "input.pdf";      // source PDF
        const string outputPdf = "signed.pdf";    // result PDF
        const string certPath = "certificate.pfx"; // PKCS#7 certificate file
        const string certPassword = "certPassword"; // certificate password

        // Verify required files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Source PDF not found: {inputPdf}");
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

            // Create an invisible signature field on the first page.
            // The rectangle values are ignored because the field will not be displayed.
            var invisibleRect = new Aspose.Pdf.Rectangle(0, 0, 0, 0);
            SignatureField sigField = new SignatureField(doc.Pages[1], invisibleRect)
            {
                Name = "Signature1"
            };
            doc.Form.Add(sigField);

            // Create a PKCS#7 object from the .pfx file
            PKCS7 pkcs = new PKCS7(certPath, certPassword);

            // Sign the field (PKCS#7). No appearance is generated because the field is invisible.
            sigField.Sign(pkcs);

            // Save the signed PDF
            doc.Save(outputPdf);

            Console.WriteLine($"PDF signed successfully. Output saved to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during signing: {ex.Message}");
        }
    }
}
