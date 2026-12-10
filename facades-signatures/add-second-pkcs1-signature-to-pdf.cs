// Add a Second PKCS#1 Signature to a PDF Page
//
// Shows how to add a visible PKCS#1 digital signature on page three of an existing PDF using
// Aspose.Pdf.Facades.PdfFileSignature and save the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // for System.Drawing.Rectangle
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms; // PKCS1, Signature

// Alias the System.Drawing.Rectangle type to avoid ambiguity with Aspose.Pdf.Rectangle
using DrawingRectangle = System.Drawing.Rectangle;

class Program
{
    static void Main()
    {
        // Paths – adjust as needed
        const string inputPdf      = "input.pdf";          // source PDF (already contains a signature)
        const string outputPdf     = "output_signed.pdf"; // PDF after adding the second signature
        const string certificate   = "certificate.pfx";   // PKCS#1 certificate file
        const string certPassword  = "certPassword";      // certificate password
        const string signatureImg  = "signature2.png";    // image for the second signature

        // Verify required files exist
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
        if (!File.Exists(signatureImg))
        {
            Console.Error.WriteLine($"Signature image not found: {signatureImg}");
            return;
        }

        // Add the second PKCS#1 signature on page 3
        using (PdfFileSignature pdfSignature = new PdfFileSignature())
        {
            // Bind the existing PDF document
            pdfSignature.BindPdf(inputPdf);

            // Set the appearance image for the signature field
            pdfSignature.SignatureAppearance = signatureImg;

            // Create the PKCS#1 signature object
            PKCS1 pkcs1 = new PKCS1(certificate, certPassword);

            // Define the rectangle (x, y, width, height) where the signature will be shown
            // Coordinates are in points (1/72 inch). Adjust as needed.
            DrawingRectangle rect = new DrawingRectangle(100, 100, 150, 50);

            // Sign the document.
            // Overload used:
            // Sign(int page, string sigName, string reason, string contact, string location,
            //      bool visible, System.Drawing.Rectangle rect, Signature signature)
            pdfSignature.Sign(
                3,                     // page number (1‑based)
                "Sig2",               // field / signature name
                "Second signature",   // reason
                "",                   // contact (optional – empty string)
                "New York, USA",     // location
                true,                  // make the signature visible
                rect,                  // appearance rectangle
                pkcs1);                // PKCS#1 signature object

            // Save the signed PDF to the output path
            pdfSignature.Save(outputPdf);
        }

        Console.WriteLine($"Second signature added. Saved to '{outputPdf}'.");
    }
}
