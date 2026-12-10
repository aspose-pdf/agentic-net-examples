// Digitally Sign PDF with Visible PKCS#1 Signature
//
// The example loads a PDF, creates a PKCS#1 digital signature using a PFX certificate, places a
// visible signature rectangle on the first page, and saves the signed document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms;
// Alias System.Drawing.Rectangle to avoid ambiguity with Aspose.Pdf.Rectangle
using DrawingRectangle = System.Drawing.Rectangle;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "signed_output.pdf";
        const string certPath = "certificate.pfx";
        const string certPassword = "password";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(certPath))
        {
            Console.Error.WriteLine($"Certificate file not found: {certPath}");
            return;
        }

        // PKCS#1 signature (uses RSA‑PKCS#1 v1.5). The class lives in Aspose.Pdf.Forms.
        var pkcs1 = new PKCS1(certPath, certPassword)
        {
            Reason = "Document approved",
            Location = "Office",
            ContactInfo = string.Empty // optional, empty to hide contact info
        };

        // Bind the PDF to the signer.
        using var signer = new PdfFileSignature();
        signer.BindPdf(inputPdf);

        // Define the visible signature rectangle (x, y, width, height).
        // Width = 300‑100 = 200, Height = 200‑100 = 100.
        var rect = new DrawingRectangle(100, 100, 200, 100);

        // Sign page 1 (pages are 1‑based). The Sign overload takes positional arguments:
        // Sign(int page, string reason, string contactInfo, string location,
        //      bool visible, System.Drawing.Rectangle rect, Signature signature)
        signer.Sign(
            1,
            pkcs1.Reason,
            pkcs1.ContactInfo,
            pkcs1.Location,
            true,
            rect,
            pkcs1);

        // Save the signed PDF.
        signer.Save(outputPdf);
        signer.Close();

        Console.WriteLine($"Signed PDF saved to '{outputPdf}'.");
    }
}
