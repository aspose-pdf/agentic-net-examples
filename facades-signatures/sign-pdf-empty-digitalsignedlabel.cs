// Sign PDF with Empty DigitalSignedLabel
//
// Loads a PDF, creates a PKCS#7 digital signature with a custom appearance where the
// DigitalSignedLabel is cleared, binds the signature to the document, signs it, and saves the
// signed PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms; // PKCS7, SignatureCustomAppearance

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

        try
        {
            // Create the PKCS7 signature object and configure custom appearance
            var pkcs7 = new PKCS7(certPath, certPassword)
            {
                // Optional: set reason, location, contact (empty strings suppress the default text)
                Reason = "",
                Location = "",
                ContactInfo = "",
                // Custom appearance – set DigitalSignedLabel to empty as required
                CustomAppearance = new SignatureCustomAppearance
                {
                    DigitalSignedLabel = string.Empty,
                    // You can also hide other default labels if needed
                    ShowReason = false,
                    ShowLocation = false,
                    ShowContactInfo = false
                }
            };

            // Bind the PDF to the signature handler
            using (var pdfSignature = new PdfFileSignature())
            {
                pdfSignature.BindPdf(inputPdf);

                // Define a rectangle for the visual signature (x, y, width, height).
                // If you do not want any visible appearance, set isVisible = false.
                var rect = new System.Drawing.Rectangle(100, 100, 200, 50);
                bool isVisible = false; // hide appearance while keeping a valid signature

                // Sign the PDF. The overload parameters are:
                // pageNumber, reason, contactInfo, location, isVisible, rectangle, signatureObject
                pdfSignature.Sign(1, "", "", "", isVisible, rect, pkcs7);

                // Save the signed PDF
                pdfSignature.Save(outputPdf);
            }

            Console.WriteLine($"PDF signed and saved to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
