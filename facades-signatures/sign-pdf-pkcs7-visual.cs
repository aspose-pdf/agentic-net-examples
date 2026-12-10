// Sign PDF with PKCS#7 Signature and Visual Appearance
//
// Demonstrates how to bind a PDF, create a PKCS#7 digital signature, place a visible signature
// rectangle, and save the signed document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms;               // PKCS7, PKCS1, PKCS7Detached, SignatureCustomAppearance live here
// Alias System.Drawing.Rectangle to avoid ambiguity with Aspose.Pdf.Rectangle
using DrawingRectangle = System.Drawing.Rectangle;

class Program
{
    static void Main()
    {
        // Paths – adjust as needed
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "signed_output.pdf";
        const string certificatePath = "certificate.pfx";
        const string certificatePassword = "certPassword";

        // Verify that required files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(certificatePath))
        {
            Console.Error.WriteLine($"Certificate file not found: {certificatePath}");
            return;
        }

        try
        {
            // PdfFileSignature implements IDisposable – wrap in using for deterministic disposal
            using (PdfFileSignature pdfSignature = new PdfFileSignature())
            {
                // Bind the source PDF to the signature object
                pdfSignature.BindPdf(inputPdfPath);

                // Create the PKCS#7 signature object (Aspose.Pdf.Forms)
                PKCS7 pkcs7 = new PKCS7(certificatePath, certificatePassword)
                {
                    Reason = "Document approval",
                    Location = "My Office"
                };

                // Define the rectangle where the visual signature will appear.
                // System.Drawing.Rectangle ctor: (x, y, width, height)
                // Original coordinates: llx=100, lly=100, urx=250, ury=150 => width=150, height=50
                DrawingRectangle signatureRect = new DrawingRectangle(100, 100, 150, 50);

                // Sign the PDF. Use the positional overload – no named parameters.
                // Signature method signature:
                // Sign(int page, string reason, string contact, string location,
                //      bool visible, System.Drawing.Rectangle rect, Signature sig)
                pdfSignature.Sign(
                    1,                     // page number (1‑based)
                    "Document approval", // reason
                    "",                   // contact (optional)
                    "My Office",          // location
                    true,                  // visible signature flag
                    signatureRect,         // rectangle defining appearance
                    pkcs7);                // signature object

                // Save the signed document to the desired output path.
                pdfSignature.Save(outputPdfPath);
            }

            Console.WriteLine($"PDF signed successfully and saved to '{outputPdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during signing: {ex.Message}");
        }
    }
}
