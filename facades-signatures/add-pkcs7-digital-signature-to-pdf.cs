// Add PKCS#7 Digital Signature with Contact Info to PDF
//
// Shows how to create a PKCS#7 signature, set reason, location, and contact information, apply it
// to a PDF using PdfFileSignature, and save the signed document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "signed_output.pdf";
        const string certificatePath = "certificate.pfx";
        const string certificatePassword = "password";

        // Verify required files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(certificatePath))
        {
            Console.Error.WriteLine($"Certificate file not found: {certificatePath}");
            return;
        }

        // Create a PKCS#7 signature object and set its properties
        var pkcs7 = new PKCS7(certificatePath, certificatePassword)
        {
            Reason = "Approved for release",
            Location = "New York, USA",
            ContactInfo = "john.doe@example.com"
            // CustomAppearance can be configured here if a visual appearance is required
        };

        // Initialize the facade signer
        var signer = new PdfFileSignature();
        signer.BindPdf(inputPdf);

        // Define a rectangle for the visible signature (optional). Set visible = false to hide appearance.
        var rect = new Rectangle(100, 100, 200, 50); // x, y, width, height

        // Sign the first page. The overload is:
        // Sign(int pageNumber, string reason, string contactInfo, string location,
        //      bool visible, System.Drawing.Rectangle rect, Signature signature)
        signer.Sign(
            1,                     // page number (1‑based)
            pkcs7.Reason,
            pkcs7.ContactInfo,
            pkcs7.Location,
            true,                  // visible = true (set to false to hide appearance)
            rect,
            pkcs7);

        // Save the signed PDF
        signer.Save(outputPdf);
        signer.Close();

        Console.WriteLine($"Signed PDF saved to: {outputPdf}");
    }
}
