// Add Invisible PKCS#7 Detached Signature to PDF
//
// Shows how to bind a PDF with Aspose.Pdf.Facades.PdfFileSignature, apply a PKCS#7 detached
// signature without any visual appearance, and save the signed file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // for System.Drawing.Rectangle
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms; // PKCS7, SignatureCustomAppearance, etc.

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "signed.pdf";
        const string certificate = "certificate.pfx";
        const string certPassword = "password";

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

        try
        {
            // Create the PKCS#7 signature object (detached by default)
            var pkcs7 = new PKCS7(certificate, certPassword)
            {
                // Optional: set reason, location, contact – empty strings suppress the text in the appearance
                Reason = "Document signed",
                Location = string.Empty,
                ContactInfo = string.Empty
                // No visual appearance is required, so we do NOT set CustomAppearance
            };

            // Create the PdfFileSignature facade and bind the source PDF
            using (var signer = new PdfFileSignature())
            {
                signer.BindPdf(inputPdf);

                // Sign the document with an invisible (no visual appearance) signature.
                // The overload expects positional arguments; named arguments are not supported for this version.
                // pageNumber = 1 (first page), isVisible = false, rectangle can be empty because it will not be rendered.
                signer.Sign(
                    1,                                 // page number (1‑based)
                    "Document signed",                // reason
                    string.Empty,                      // contact info
                    string.Empty,                      // location
                    false,                             // isVisible – false means no appearance
                    Rectangle.Empty,                   // rectangle – ignored when isVisible is false
                    pkcs7);                            // PKCS7 signature object

                // Save the signed PDF
                signer.Save(outputPdf);
            }

            Console.WriteLine($"Signed PDF saved to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
