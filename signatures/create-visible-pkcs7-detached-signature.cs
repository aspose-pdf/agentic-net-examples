// Create Visible PKCS#7 Detached Signature on PDF Page
//
// Demonstrates loading a PDF, adding a visible signature field on the first page, applying a PKCS#7
// detached signature with SHA‑256, and saving the signed document.
//
// Aspose.PDF for .NET 26.11.0 example (Signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Signatures;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "signed.pdf";
        const string certificatePath = "certificate.pfx";
        const string certificatePassword = "password";

        // Verify required files exist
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

        // Load the PDF document (core API, no Facades)
        Document doc = new Document(inputPdfPath);

        // Create a visible signature field on page 1
        var rect = new Rectangle(100, 100, 250, 150); // left, bottom, right, top
        var sigField = new SignatureField(doc.Pages[1], rect)
        {
            PartialName = "Signature1"
        };
        // Add the field to the form on page 1
        doc.Form.Add(sigField, 1);

        // Prepare a detached PKCS#7 signature using SHA‑256 (default algorithm is SHA‑256)
        var pkcs7 = new PKCS7Detached(certificatePath, certificatePassword)
        {
            Reason = "Document approval",
            Location = "Office",
            ContactInfo = "support@example.com"
        };

        // Sign the field – the signature is written directly into the PDF stream
        sigField.Sign(pkcs7);

        // Save the signed PDF
        doc.Save(outputPdfPath);

        Console.WriteLine($"Signed PDF saved to '{outputPdfPath}'.");
    }
}
