// Add Visible PKCS#7 Signature with Custom Appearance to PDF
//
// Demonstrates creating a PKCS#7 digital signature, customizing its visual appearance, placing it
// in a defined rectangle, and saving the signed PDF using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Forms;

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

        // Create a PKCS#7 signature object and configure its appearance
        PKCS7 pkcs7 = new PKCS7(certPath, certPassword)
        {
            Reason = "Approved",
            Location = "Office",
            ContactInfo = "contact@example.com",
            CustomAppearance = new SignatureCustomAppearance
            {
                // BackgroundColor expects Aspose.Pdf.Color; convert from System.Drawing.Color
                BackgroundColor = Aspose.Pdf.Color.FromRgb(System.Drawing.Color.LightGray),
                ShowReason = true,
                ShowLocation = true,
                ShowContactInfo = true,
                FontSize = 8,
                DigitalSignedLabel = "Signed by"
            }
        };

        // Define the visible signature rectangle (lower‑left x, lower‑left y, upper‑right x, upper‑right y)
        Aspose.Pdf.Rectangle signatureRect = new Aspose.Pdf.Rectangle(100, 100, 300, 150);

        // Load the PDF document
        Document doc = new Document(inputPdf);

        // Add a signature field to the document's form collection
        SignatureField sigField = new SignatureField(doc, signatureRect)
        {
            Name = "Signature1"
        };
        doc.Form.Add(sigField);

        // Sign the field with the PKCS#7 object
        sigField.Sign(pkcs7);

        // Save the signed PDF
        doc.Save(outputPdf);

        Console.WriteLine($"Signed PDF saved to '{outputPdf}'.");
    }
}
