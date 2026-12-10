// Sign PDF with PKCS#12 and Visible Signature Covering Half Page
//
// Demonstrates loading a PDF, calculating a rectangle that spans half the page width, creating a
// PKCS#12 (PFX) signature, applying a visible signature using the PdfFileSignature facade, and
// saving the signed document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms; // PKCS7, PKCS1, PKCS7Detached, SignatureCustomAppearance
// Alias System.Drawing.Rectangle to avoid ambiguity with Aspose.Pdf.Rectangle
using DrawingRectangle = System.Drawing.Rectangle;

class Program
{
    static void Main()
    {
        // Input PDF, output PDF and PKCS#12 certificate paths
        const string inputPdfPath   = "input.pdf";
        const string outputPdfPath  = "signed_output.pdf";
        const string certPath       = "certificate.pfx";
        const string certPassword   = "certPassword";

        // Verify files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(certPath))
        {
            Console.Error.WriteLine($"Certificate file not found: {certPath}");
            return;
        }

        // Load the PDF to obtain page dimensions (Aspose.Pdf.Document is needed for this)
        Document pdfDoc = new Document(inputPdfPath);
        // Get size of the first page (1‑based indexing)
        Aspose.Pdf.Rectangle pageRect = pdfDoc.Pages[1].Rect;

        // Compute half of the page width
        double pageWidth  = pageRect.URX - pageRect.LLX;
        double halfWidth  = pageWidth / 2.0;
        double pageHeight = pageRect.URY - pageRect.LLY;

        // Build a System.Drawing.Rectangle that covers the left half of the page (full height)
        // System.Drawing.Rectangle uses integer values, so we cast safely.
        var signatureRect = new DrawingRectangle(
            (int)pageRect.LLX,               // X (lower‑left X)
            (int)pageRect.LLY,               // Y (lower‑left Y)
            (int)halfWidth,                  // Width (half of page width)
            (int)pageHeight                  // Height (full page height)
        );

        // Prepare PKCS#12 (PFX) signature – PKCS7 lives in Aspose.Pdf.Forms
        PKCS7 pkcs7 = new PKCS7(certPath, certPassword)
        {
            Reason   = "Document approved",
            Location = "Company HQ",
            ContactInfo = "contact@example.com"
        };

        // Create the facade, bind the source PDF and sign it.
        PdfFileSignature pdfSignature = new PdfFileSignature();
        pdfSignature.BindPdf(inputPdfPath);

        // Sign the first page. Use the positional overload – there is no named argument "pageNumber".
        pdfSignature.Sign(
            1,                                 // page number (1‑based)
            pkcs7.Reason,                      // reason
            pkcs7.ContactInfo,                 // contact info
            pkcs7.Location,                    // location
            true,                              // visible signature flag
            signatureRect,                     // rectangle where the signature will appear
            pkcs7                              // the PKCS7 signature object
        );

        // Save the signed PDF
        pdfSignature.Save(outputPdfPath);
        pdfSignature.Close();

        Console.WriteLine($"PDF signed successfully and saved to '{outputPdfPath}'.");
    }
}
