// Sign PDF with Custom Font Size Appearance
//
// Shows how to load a PDF, create a PKCS7 digital signature with a larger font size in the visible
// signature appearance, apply the signature to the document, and save the signed PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms; // PKCS7, SignatureCustomAppearance
using System.Drawing; // System.Drawing.Rectangle

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "signed_output.pdf";
        const string certificate = "certificate.pfx";
        const string certPassword = "password";
        const string reason = "Document approval";
        const string location = "New York";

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

        // Create the PKCS7 signature object and configure a custom appearance.
        var pkcs7 = new PKCS7(certificate, certPassword)
        {
            Reason = reason,
            Location = location,
            ContactInfo = string.Empty, // suppress contact info if not needed
            CustomAppearance = new SignatureCustomAppearance
            {
                FontSize = 20 // larger font size for the appearance text
            }
        };

        // Initialize the facade, bind the source PDF, sign, and save.
        var pdfSignature = new PdfFileSignature();
        pdfSignature.BindPdf(inputPdf);

        // Define a rectangle for the visible signature (position on the first page).
        // Adjust X, Y, Width, Height as required.
        var rect = new Rectangle(100, 100, 200, 60);

        // Sign the document. The overload used is:
        // Sign(int pageNumber, string reason, string contact, string location,
        //      bool visible, Rectangle rect, Signature signature)
        pdfSignature.Sign(1, reason, string.Empty, location, true, rect, pkcs7);

        // Save the signed PDF.
        pdfSignature.Save(outputPdf);
        pdfSignature.Close();

        Console.WriteLine($"PDF signed and saved to '{outputPdf}'.");
    }
}
