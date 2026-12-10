// Add Visible PKCS#7 Signature to PDF
//
// Demonstrates how to create a visible PKCS#7 digital signature on the first page of a PDF using
// Aspose.Pdf, setting custom reason, location, and contact information, and then saving the signed
// document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "signed.pdf";
        const string certificate = "certificate.pfx";
        const string certPassword = "certPassword";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }
        if (!File.Exists(certificate))
        {
            Console.Error.WriteLine($"Certificate file not found: {certificate}");
            return;
        }

        // Load the PDF document
        Document doc = new Document(inputPdf);

        // Define the rectangle for the visible signature (lower‑left X,Y and upper‑right X,Y)
        // Here we place the signature at (100,100) with a width of 150 and height of 50 points.
        var signatureRect = new Aspose.Pdf.Rectangle(100, 100, 250, 150);

        // Create a signature field on page 1 and add it to the form collection
        SignatureField sigField = new SignatureField(doc, signatureRect)
        {
            Name = "Signature1"
        };
        doc.Form.Add(sigField);

        // Create a PKCS#7 signature object with custom metadata
        PKCS7 pkcs7 = new PKCS7(certificate, certPassword)
        {
            Reason = "Document approved for release",
            Location = "New York, USA",
            ContactInfo = "john.doe@example.com"
        };

        // Apply the PKCS#7 signature to the field (visible because the field has a rectangle)
        sigField.Sign(pkcs7);

        // Save the signed PDF
        doc.Save(outputPdf);

        Console.WriteLine($"Signed PDF saved to '{outputPdf}'.");
    }
}
