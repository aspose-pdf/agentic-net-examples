// Sign PDF with Visible PKCS#1 Signature at Bottom Center
//
// Demonstrates loading a PDF, calculating a bottom‑center signature rectangle on the first page,
// binding a PdfFileSignature, creating a PKCS#7 signature (using PKCS#1 internally), applying a
// visible signature, and saving the signed document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms; // PKCS7 and related classes are in this namespace

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "signed.pdf";
        const string certPath = "certificate.pfx";
        const string certPassword = "password";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        if (!File.Exists(certPath))
        {
            Console.Error.WriteLine($"Certificate file not found: {certPath}");
            return;
        }

        // Load the PDF to obtain page dimensions (only needed for rectangle calculation)
        using (Document doc = new Document(inputPdf))
        {
            int pageNumber = 1;                     // sign the first page
            double sigWidth = 200;                  // desired signature width (points)
            double sigHeight = 50;                  // desired signature height (points)

            double pageWidth = doc.Pages[pageNumber].PageInfo.Width;

            // Position rectangle at bottom‑center of the page
            double llx = (pageWidth - sigWidth) / 2; // lower‑left X
            double lly = 0;                         // lower‑left Y (bottom edge)

            // System.Drawing.Rectangle is required by PdfFileSignature.Sign, so fully qualify it
            var sigRect = new System.Drawing.Rectangle(
                (int)Math.Round(llx),
                (int)Math.Round(lly),
                (int)Math.Round(sigWidth),
                (int)Math.Round(sigHeight));

            // Bind the PDF to the signature object
            var pdfSignature = new PdfFileSignature();
            pdfSignature.BindPdf(inputPdf);

            // Create a PKCS#7 signature object (PKCS#1 is the algorithm used internally)
            var pkcs = new PKCS7(certPath, certPassword);

            // Sign the document – visible signature placed in sigRect on pageNumber
            pdfSignature.Sign(pageNumber, true, sigRect, pkcs);

            // Save the signed PDF
            pdfSignature.Save(outputPdf);
        }

        Console.WriteLine($"Signed PDF saved to '{outputPdf}'.");
    }
}
