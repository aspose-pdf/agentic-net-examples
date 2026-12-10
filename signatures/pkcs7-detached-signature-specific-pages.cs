// Create PKCS#7 Detached Signature on Specific PDF Pages
//
// Demonstrates loading a PDF, adding invisible signature fields on pages 2 and 4, applying a PKCS#7
// detached digital signature, and saving the signed document.
//
// Aspose.PDF for .NET 26.11.0 example (Signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms; // SignatureField, PKCS7Detached

class Program
{
    static void Main()
    {
        // Paths for the input PDF, output PDF and the signing certificate (PFX)
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "signed.pdf";
        const string certificatePath = "certificate.pfx";
        const string certificatePassword = "password";

        // Verify that required files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(certificatePath))
        {
            Console.Error.WriteLine($"Certificate file not found: {certificatePath}");
            return;
        }

        // Load the PDF document using the core API
        Document doc = new Document(inputPdfPath);

        // Create a PKCS#7 detached signature (no visible appearance)
        PKCS7Detached pkcs7 = new PKCS7Detached(certificatePath, certificatePassword)
        {
            Reason = "Document signed",
            Location = "Location"
        };

        // Sign page 2 (invisible field – zero‑size rectangle)
        SignatureField fieldPage2 = new SignatureField(doc.Pages[2], new Rectangle(0, 0, 0, 0));
        doc.Form.Add(fieldPage2, 2);
        fieldPage2.Sign(pkcs7);

        // Sign page 4 (invisible field – zero‑size rectangle)
        SignatureField fieldPage4 = new SignatureField(doc.Pages[4], new Rectangle(0, 0, 0, 0));
        doc.Form.Add(fieldPage4, 4);
        fieldPage4.Sign(pkcs7);

        // Save the signed PDF to the output path
        doc.Save(outputPdfPath);

        Console.WriteLine($"Signed PDF saved to '{outputPdfPath}'.");
    }
}
