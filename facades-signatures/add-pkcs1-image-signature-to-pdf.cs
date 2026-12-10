// Add PKCS#1 Image Signature to PDF
//
// Shows how to bind a PDF, create a PKCS#1 signature that uses an image as its visual appearance,
// and save the signed PDF using Aspose.Pdf.Facades.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // Rectangle
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPdf        = "input.pdf";
        const string outputPdf       = "signed_output.pdf";
        const string signatureImage  = "signature.png";

        // Validate required files
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(signatureImage))
        {
            Console.Error.WriteLine($"Signature image not found: {signatureImage}");
            return;
        }

        // Create a PKCS#1 signature that uses the image as its visual appearance.
        // PKCS#1 does not require a certificate – it simply embeds the image.
        PKCS1 pkcs1;
        using (FileStream imgStream = File.OpenRead(signatureImage))
        {
            pkcs1 = new PKCS1(imgStream);
        }
        // Optional metadata (these values are passed to the Sign overload).
        const string reason      = "Approved for release";
        const string location    = "New York, USA";
        const string contactInfo = "john.doe@example.com";

        // Bind the PDF to the facade signer.
        var pdfSigner = new PdfFileSignature();
        pdfSigner.BindPdf(inputPdf);

        // Define the rectangle (x, y, width, height) where the visible signature will appear.
        // Values are in points (1 point = 1/72 inch).
        var rect = new Rectangle(100, 100, 200, 60);

        // Sign the document using the overload that accepts page number, metadata, visibility flag,
        // rectangle and the PKCS1 signature object.
        pdfSigner.Sign(
            1,               // page number (1‑based)
            reason,
            contactInfo,
            location,
            true,            // make the signature visible
            rect,
            pkcs1);

        // Save the signed PDF.
        pdfSigner.Save(outputPdf);
        pdfSigner.Close();

        Console.WriteLine($"Signed PDF saved to '{outputPdf}'.");
    }
}
