// Sign PDF Invisibly and Hide "Digitally signed by" Caption
//
// Demonstrates how to bind a PDF to PdfFileSignature, create a PKCS7 signature, hide the default
// "Digitally signed by" label using a custom appearance, and save the signed PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms; // PKCS7, SignatureCustomAppearance

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "signed_output.pdf";
        const string certificatePath = "certificate.pfx";
        const string certificatePassword = "certPassword";

        // Verify required files exist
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
            // Bind the PDF to the signature facade
            var pdfSignature = new PdfFileSignature();
            pdfSignature.BindPdf(inputPdfPath);

            // Create a PKCS7 signature object from the PFX file
            var pkcs7 = new PKCS7(certificatePath, certificatePassword)
            {
                // Optional: set reason/location/contact – empty strings suppress the corresponding text
                Reason = "",
                Location = "",
                ContactInfo = "",
                // Hide the default "Digitally signed by" caption
                CustomAppearance = new SignatureCustomAppearance
                {
                    DigitalSignedLabel = string.Empty, // removes the caption
                    ShowReason = false,
                    ShowLocation = false,
                    ShowContactInfo = false
                }
            };

            // Define a rectangle for the (invisible) signature appearance – required even when visible = false
            var rect = new System.Drawing.Rectangle(0, 0, 0, 0);

            // Sign the document. The overload is:
            // Sign(int pageNumber, string reason, string contactInfo, string location,
            //      bool visible, System.Drawing.Rectangle rect, Signature signature)
            pdfSignature.Sign(1, pkcs7.Reason, pkcs7.ContactInfo, pkcs7.Location, false, rect, pkcs7);

            // Save the signed PDF
            pdfSignature.Save(outputPdfPath);
            pdfSignature.Close();

            Console.WriteLine($"PDF signed successfully and saved to '{outputPdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during signing: {ex.Message}");
        }
    }
}
