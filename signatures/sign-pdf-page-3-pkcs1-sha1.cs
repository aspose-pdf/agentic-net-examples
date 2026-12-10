// Sign PDF Page 3 with PKCS#1 SHA-1
//
// Loads a PDF, adds a visible signature field on page 3, creates a PKCS#1 signature using a PFX
// certificate with a SHA‑1 digest, and saves the signed PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "signed_output.pdf";
        const string certificatePath = "certificate.pfx";
        const string certificatePassword = "certPassword";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(certificatePath))
        {
            Console.Error.WriteLine($"Certificate file not found: {certificatePath}");
            return;
        }

        // Load the PDF into an expandable memory stream (required for signing)
        byte[] pdfBytes = File.ReadAllBytes(inputPdfPath);
        using var sourceStream = new MemoryStream();
        sourceStream.Write(pdfBytes, 0, pdfBytes.Length);
        sourceStream.Position = 0;
        var doc = new Document(sourceStream);

        // Define the rectangle for the visible signature (points)
        var signatureRect = new Rectangle(100, 100, 250, 150);

        // Create a signature field on page 3 (pages are 1‑based)
        var signatureField = new SignatureField(doc.Pages[3], signatureRect)
        {
            PartialName = "Signature1"
        };
        // Add the field to the document's form collection
        doc.Form.Add(signatureField, 3);

        // Prepare PKCS#1 signature with SHA‑1 digest
        var pkcs1 = new PKCS1(certificatePath, certificatePassword)
        {
            Reason = "Document approval",
            Location = "Office",
            ContactInfo = "contact@example.com",
            // SHA‑1 digest via TimestampSettings (no TSA URL needed)
            TimestampSettings = new TimestampSettings(null, null, DigestHashAlgorithm.Sha1)
        };

        // Sign the field – this writes the signed PDF back into the source stream
        signatureField.Sign(pkcs1);

        // The stream already contains the signed PDF; write it out
        File.WriteAllBytes(outputPdfPath, sourceStream.ToArray());

        Console.WriteLine($"Signed PDF saved to '{outputPdfPath}'.");
    }
}
