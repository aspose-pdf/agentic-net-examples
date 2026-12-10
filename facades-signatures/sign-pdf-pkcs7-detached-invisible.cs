// Sign PDF with PKCS#7 Detached Invisible Signature
//
// Demonstrates using Aspose.Pdf.Facades.PdfFileSignature and a PKCS7 object to apply an invisible
// PKCS#7 detached digital signature to a PDF, setting reason, location, and contact information,
// then saving the signed document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // for System.Drawing.Rectangle
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms; // PKCS7, etc.

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "signed_output.pdf";
        const string certificate = "certificate.pfx";
        const string certPassword = "password";
        const string reason = "Document approved";
        const string location = ""; // empty to suppress location text
        const string contact = "";   // empty to suppress contact text

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(certificate))
        {
            Console.Error.WriteLine($"Certificate file not found: {certificate}");
            return;
        }

        // Create a PKCS#7 detached signature object.
        var pkcs7 = new PKCS7(certificate, certPassword)
        {
            Reason = reason,
            Location = location,
            ContactInfo = contact
            // CustomAppearance can be set here if a visible signature is required.
        };

        // Bind the PDF to the facade.
        var signer = new PdfFileSignature();
        signer.BindPdf(inputPdf);

        // Define a rectangle – it is required even for an invisible signature.
        // Using (0,0,0,0) together with visible = false creates a signature without appearance.
        var rect = new System.Drawing.Rectangle(0, 0, 0, 0);

        // Sign the first page (page numbers are 1‑based). visible = false => no appearance.
        // Use positional arguments because the overload does not support named parameters.
        signer.Sign(
            1,          // pageNumber (1‑based)
            reason,    // reason
            contact,   // contactInfo
            location,  // locationInfo
            false,     // visible
            rect,      // signature rectangle
            pkcs7);    // PKCS7 signature object

        // Save the signed document.
        signer.Save(outputPdf);
        signer.Close();

        Console.WriteLine($"Signed PDF saved to '{outputPdf}'.");
    }
}
