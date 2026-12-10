// Sign PDF with PKCS#7 Using Base64‑Encoded Certificate
//
// Demonstrates loading a PDF, creating a digital signature field on page 1, and signing it with a
// PKCS#7 signature built from a Base64‑encoded X509Certificate2.
//
// Aspose.PDF for .NET 26.11.0 example (Signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "signed_output.pdf";

        // Base64‑encoded PFX (PKCS#12) certificate containing the private key.
        // Replace the placeholder with the actual Base64 string.
        const string base64Certificate = "MIIB..."; // TODO: insert actual Base64 data
        const string certificatePassword = ""; // Set if the PFX is password‑protected

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the X509Certificate2 from the Base64 string.
        X509Certificate2 certificate;
        try
        {
            byte[] certBytes = Convert.FromBase64String(base64Certificate);
            certificate = new X509Certificate2(certBytes, certificatePassword, X509KeyStorageFlags.Exportable);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load certificate: {ex.Message}");
            return;
        }

        // Load the PDF document.
        Document pdfDoc = new Document(inputPdfPath);

        // Define the rectangle where the visible signature will appear (lower‑left X,Y, upper‑right X,Y).
        var signatureRect = new Rectangle(100, 100, 300, 200);

        // Create a signature field on page 1.
        var signatureField = new SignatureField(pdfDoc.Pages[1], signatureRect)
        {
            Name = "Signature1"
        };
        pdfDoc.Form.Add(signatureField, 1); // add to page 1 (1‑based index)

        // Build the external signature object from the X509Certificate2.
        var externalSignature = new ExternalSignature(certificate)
        {
            Reason = "Document signed",
            Location = "Location",
            ContactInfo = "contact@example.com"
            // SignatureDate is set automatically; TimestampSettings can be added if required.
        };

        // Sign the field.
        signatureField.Sign(externalSignature);

        // Save the signed PDF.
        pdfDoc.Save(outputPdfPath);
        Console.WriteLine($"Signed PDF saved to '{outputPdfPath}'.");
    }
}
