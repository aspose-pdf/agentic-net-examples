// Sign PDF with Custom Locale Appearance
//
// Demonstrates loading a PDF, creating a PKCS7 digital signature with a French culture custom
// appearance, applying a visible signature, and saving the signed document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Globalization;
using System.Drawing;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms; // PKCS7, SignatureCustomAppearance

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "signed_output.pdf";
        const string certificate = "certificate.pfx";
        const string certPassword = "certPassword";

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
            // 1. Create the facade and bind the source PDF.
            var pdfSignature = new PdfFileSignature();
            pdfSignature.BindPdf(inputPdf);

            // 2. Build the PKCS7 signature object.
            var pkcs7 = new PKCS7(certificate, certPassword)
            {
                // Optional metadata – empty strings suppress the corresponding text.
                Reason = "Document approval",
                Location = "Paris",
                ContactInfo = "john.doe@example.com",
                // 3. Set a custom appearance with a non‑default locale (e.g., French).
                CustomAppearance = new SignatureCustomAppearance
                {
                    Culture = new CultureInfo("fr-FR"),
                    FontSize = 8,
                    ShowReason = true,
                    ShowLocation = true,
                    ShowContactInfo = true
                }
            };

            // 4. Define the rectangle where the visible signature will be placed.
            //    (x, y, width, height) – coordinates are in points.
            var rect = new Rectangle(100, 100, 200, 60);

            // 5. Sign the document using the overload that accepts positional arguments.
            pdfSignature.Sign(
                1,                     // page number (1‑based)
                pkcs7.Reason,
                pkcs7.ContactInfo,
                pkcs7.Location,
                true,                  // visible signature flag
                rect,                  // signature rectangle
                pkcs7);                // PKCS7 signature object

            // 6. Write the signed PDF to the output file.
            pdfSignature.Save(outputPdf);
            pdfSignature.Close();

            Console.WriteLine($"PDF signed and saved to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
