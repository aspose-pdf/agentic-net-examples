// Sign PDF with PKCS#7 Signature at Top of First Page
//
// Demonstrates loading a PDF, adding a signature field positioned at the top of the first page,
// applying a PKCS#7 digital signature, and saving the signed document.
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

        // Load the PDF document
        Document doc = new Document(inputPdf);

        // Obtain the height of the first page (required for rectangle positioning)
        double pageHeight = doc.Pages[1].PageInfo.Height;

        // Define a rectangle at the top of the first page (coordinates are in points)
        double llx = 100;                     // lower‑left X
        double lly = pageHeight - 80;         // lower‑left Y
        double urx = 300;                     // upper‑right X
        double ury = pageHeight - 30;         // upper‑right Y

        // Create the signature field with the desired rectangle
        Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(llx, lly, urx, ury);
        SignatureField sigField = new SignatureField(doc, rect)
        {
            Name = "Signature1"
        };
        // Add the field to the document's form collection
        doc.Form.Add(sigField);

        // Create the PKCS#7 signature object
        PKCS7 pkcs7 = new PKCS7(certPath, certPassword)
        {
            Reason = "Document signed via Aspose.PDF",
            Location = string.Empty,
            ContactInfo = string.Empty
        };

        // Sign the field
        sigField.Sign(pkcs7);

        // Save the signed PDF
        doc.Save(outputPdf);

        Console.WriteLine($"Signed PDF saved to '{outputPdf}'.");
    }
}
