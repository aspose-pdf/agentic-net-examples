// Digitally Sign PDF with Visible Image using Aspose.Pdf
//
// Demonstrates how to load a PDF, apply a digital PKCS#7 signature with a visible image appearance,
// and save the signed document using Aspose.Pdf Facades.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using System.Security.Cryptography.X509Certificates;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        // ---------------------------------------------------------------------
        // 1.  Input / output / resource file paths (replace with your own paths)
        // ---------------------------------------------------------------------
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "signed_output.pdf";
        const string signatureImagePath = "signature.png";   // image that will appear in the signature field
        const string certificatePath = "certificate.pfx";   // PKCS#12 file containing the private key
        const string certificatePassword = "certPassword";

        // ---------------------------------------------------------------------
        // 2.  Basic validation – abort early if any required file is missing
        // ---------------------------------------------------------------------
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(signatureImagePath))
        {
            Console.Error.WriteLine($"Signature image not found: {signatureImagePath}");
            return;
        }
        if (!File.Exists(certificatePath))
        {
            Console.Error.WriteLine($"Certificate file not found: {certificatePath}");
            return;
        }

        // ---------------------------------------------------------------------
        // 3.  Create the Facades signer, bind the source PDF and configure the
        //    appearance (image) and the signing certificate.
        // ---------------------------------------------------------------------
        using (PdfFileSignature signer = new PdfFileSignature())
        {
            // Bind the PDF that will be signed
            signer.BindPdf(inputPdfPath);

            // The visual appearance of the signature – a path to an image file.
            signer.SignatureAppearance = signatureImagePath;

            // Create a PKCS7 signature object that loads the certificate from the PFX.
            // This replaces the obsolete X509Certificate2 constructor and the missing
            // PdfFileSignature.Certificate property.
            PKCS7 pkcs7 = new PKCS7(certificatePath, certificatePassword)
            {
                Reason = "I agree",
                ContactInfo = "contact@example.com",
                Location = "New York, USA"
            };

            // -----------------------------------------------------------------
            // 4.  Define the rectangle (position & size) where the visible signature
            //     will be placed.  Coordinates are expressed in points (1/72 inch)
            //     and the origin is the lower‑left corner of the page.
            // -----------------------------------------------------------------
            System.Drawing.Rectangle rect = new System.Drawing.Rectangle(100, 100, 200, 50);

            // -----------------------------------------------------------------
            // 5.  Perform the signing operation.  The overload used below takes:
            //        * page number (1‑based)
            //        * reason, contact info, location strings (already set on pkcs7 –
            //          they are also required by the overload, so we pass the same values)
            //        * a flag indicating whether the signature should be visible
            //        * the rectangle defined above
            //        * the PKCS7 object that carries the certificate and appearance data
            // -----------------------------------------------------------------
            signer.Sign(
                1,                     // page number (1‑based)
                pkcs7.Reason,          // reason for signing
                pkcs7.ContactInfo,     // contact information
                pkcs7.Location,        // location
                true,                  // make the signature visible
                rect,                  // rectangle on the page
                pkcs7);                // signature object containing the certificate

            // -----------------------------------------------------------------
            // 6.  Save the signed PDF to the desired output path.
            // -----------------------------------------------------------------
            signer.Save(outputPdfPath);
        }

        Console.WriteLine($"Signed PDF saved to '{outputPdfPath}'.");
    }
}
