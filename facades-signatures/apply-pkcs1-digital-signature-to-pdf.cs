// Apply PKCS#1 Digital Signature to PDF with Reason and Location
//
// Demonstrates how to bind a PDF, create a PKCS#1 signature from a PFX file, add a visible
// signature with reason and location, and save the signed document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.Drawing;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        // Paths to the source PDF, output PDF and the PKCS#1 certificate (PFX)
        const string inputPdf      = "input.pdf";
        const string outputPdf     = "signed.pdf";
        const string certificate   = "certificate.pfx";
        const string certPassword  = "password";

        // Signature metadata
        const string reason   = "Document approved";
        const string location = "New York, USA";

        // Validate required files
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

        // Create the PKCS#1 signature object from the PFX file
        PKCS1 pkcs = new PKCS1(certificate, certPassword);

        // Define a visible signature rectangle (x, y, width, height)
        // Coordinates are in points (1/72 inch) with origin at the lower‑left corner of the page.
        Rectangle signatureRect = new Rectangle(100, 100, 200, 50);

        // Initialise the PdfFileSignature facade and bind the source PDF
        PdfFileSignature signer = new PdfFileSignature();
        signer.BindPdf(inputPdf);

        // Sign the first page using the positional overload (no named arguments)
        signer.Sign(
            1,               // page number (1‑based)
            reason,          // reason
            "",             // contact info
            location,        // location
            true,            // visible signature flag
            signatureRect,   // signature rectangle
            pkcs);           // PKCS#1 object

        // Save the signed document
        signer.Save(outputPdf);

        Console.WriteLine($"Signed PDF saved to '{outputPdf}'.");
    }
}
