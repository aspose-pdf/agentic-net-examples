// Create PKCS#7 Digital Signature on PDF Page Using Aspose.Pdf
//
// Demonstrates loading a PDF, adding a signature field on the second page, signing it with a PKCS#7
// certificate from a .pfx file, and saving the signed document.
//
// Aspose.PDF for .NET 26.11.0 example (Signatures), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Signatures;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "signed.pdf";
        const string pfxPath = "certificate.pfx";
        const string pfxPassword = "pfxPassword";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(pfxPath))
        {
            Console.Error.WriteLine($"Certificate file not found: {pfxPath}");
            return;
        }

        // Load the PDF document
        var doc = new Document(inputPdf);

        // Access the existing AcroForm (Document.Form is read‑only and created automatically)
        var form = doc.Form;

        // Define the signature rectangle (lower‑left X, lower‑left Y, upper‑right X, upper‑right Y)
        var signatureRect = new Rectangle(100, 100, 250, 150);

        // Create a signature field on page 2
        var page = doc.Pages[2];
        var signatureField = new SignatureField(page, signatureRect)
        {
            PartialName = "Signature1"
        };
        // Add the field to the form; the overload expects the page number (int)
        form.Add(signatureField, 2);

        // Sign the field using a PKCS#7 certificate (.pfx)
        var pkcs7 = new PKCS7(pfxPath, pfxPassword);
        signatureField.Sign(pkcs7);

        // Save the signed PDF
        doc.Save(outputPdf);
        Console.WriteLine($"Signed PDF saved to '{outputPdf}'.");
    }
}
