// Create PDF with Digital Signature Field
//
// Demonstrates how to create a new PDF, add a signature field named 'Approval', configure a PKCS#7
// digital signature using a certificate, and save the signed document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        // Paths – adjust as needed
        const string outputPdf = "ApprovedForm.pdf";
        const string certPath  = "certificate.pfx";   // PKCS#12 file
        const string certPwd   = "password";          // certificate password

        // Ensure the certificate file exists
        if (!File.Exists(certPath))
        {
            Console.Error.WriteLine($"Certificate not found: {certPath}");
            return;
        }

        // Create a new PDF document with a single blank page
        using (Document doc = new Document())
        {
            doc.Pages.Add(); // adds page 1

            // Define the rectangle where the signature field will appear
            Rectangle rect = new Rectangle(100, 500, 300, 550);

            // Create the signature field on page 1
            SignatureField sigField = new SignatureField(doc.Pages[1], rect)
            {
                PartialName = "Approval" // field name
                // Tooltip is not supported on SignatureField in this API version
            };

            // Add the field to the document's AcroForm
            doc.Form.Add(sigField);

            // Prepare the PKCS#7 signature using the provided certificate
            PKCS7 pkcs7 = new PKCS7(certPath, certPwd)
            {
                Reason   = "Document approved",
                Location = "Company HQ"
            };

            // Apply the digital signature to the field
            sigField.Sign(pkcs7);

            // Save the signed PDF
            doc.Save(outputPdf);
        }

        Console.WriteLine($"Signed PDF saved to '{outputPdf}'.");
    }
}
