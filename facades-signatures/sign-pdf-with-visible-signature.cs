// Sign PDF with Visible Signature and Custom Font
//
// Demonstrates how to load a PDF, configure a PKCS7 digital signature with custom font settings,
// apply a visible signature using the Facades API, and save the signed document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms; // PKCS7, SignatureCustomAppearance, Color

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "signed_output.pdf";
        const string certificatePath = "certificate.pfx";
        const string certificatePassword = "password";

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

        // ---------------------------------------------------------------------
        // 1. Prepare the PKCS7 signature object.
        //    The visual appearance (font family, size, colour) is configured
        //    through the CustomAppearance property – there is no
        //    SignatureAppearance class in Aspose.Pdf.
        // ---------------------------------------------------------------------
        var pkcs7 = new PKCS7(certificatePath, certificatePassword)
        {
            Reason = "Document approved",
            Location = "New York",
            ContactInfo = "contact@example.com",
            CustomAppearance = new SignatureCustomAppearance
            {
                FontFamilyName = "Arial",
                FontSize = 12,
                ForegroundColor = Color.Black // text colour
            }
        };

        // ---------------------------------------------------------------------
        // 2. Sign the PDF using the Facades API (PdfFileSignature).
        //    The overload that accepts a PKCS7 object also lets us specify a
        //    visible rectangle on the page.
        // ---------------------------------------------------------------------
        using var signer = new PdfFileSignature();
        signer.BindPdf(inputPdf);

        // Define where the signature will appear (x, y, width, height).
        // Adjust the values to suit your document.
        var rect = new System.Drawing.Rectangle(100, 100, 200, 60);

        // Pages are 1‑based. The overload parameters are:
        //   pageNumber, reason, contactInfo, location, visible, rect, pkcs7
        signer.Sign(1, pkcs7.Reason, pkcs7.ContactInfo, pkcs7.Location, true, rect, pkcs7);

        signer.Save(outputPdf);
        signer.Close();

        Console.WriteLine($"Signed PDF saved to '{outputPdf}'.");
    }
}
