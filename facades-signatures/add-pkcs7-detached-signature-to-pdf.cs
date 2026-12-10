// Add PKCS#7 Detached Signature to PDF on Specific Page
//
// Demonstrates how to bind a PDF, create a PKCS#7 detached signature, place a visible signature on
// page four, and save the signed document using Aspose.Pdf.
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
        const string inputPdfPath = "input.pdf";
        const string signedPdfPath = "signed_output.pdf";
        const string certificatePath = "certificate.pfx";
        const string certificatePassword = "certPassword";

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

        try
        {
            using (PdfFileSignature pdfSignature = new PdfFileSignature())
            {
                // Bind the source PDF document
                pdfSignature.BindPdf(inputPdfPath);

                // Create a PKCS#7 detached signature object
                var pkcs7 = new PKCS7(certificatePath, certificatePassword)
                {
                    Reason = "Document approval",
                    Location = "My Company",
                    ContactInfo = string.Empty // suppress contact info text
                };

                // Define the appearance rectangle on page 4 (x, y, width, height) – points (1/72 inch)
                var rect = new Rectangle(100, 100, 200, 100);

                // Sign page 4. "visible" set to true to include an appearance; set to false for invisible.
                // Use positional arguments because the overload does not support named parameters for pageNumber.
                pdfSignature.Sign(
                    4,                     // page number (1‑based)
                    "Document approval", // reason
                    string.Empty,          // contact info
                    "My Company",         // location
                    true,                  // visible flag
                    rect,                  // signature rectangle
                    pkcs7);                // PKCS#7 signature object

                // Save the signed PDF
                pdfSignature.Save(signedPdfPath);
            }

            Console.WriteLine($"Signed PDF saved to '{signedPdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during signing: {ex.Message}");
        }
    }
}
