// Create PKCS#7 Digital Signature on a PDF
//
// Demonstrates loading a PDF, adding a visible signature field on the first page, applying a PKCS#7
// signature from a .pfx file, and saving the signed document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Signatures), compile-tested before publishing.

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
        const string pfxPath = "certificate.pfx";
        const string pfxPassword = "pfxPassword";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(pfxPath))
        {
            Console.Error.WriteLine($"PFX file not found: {pfxPath}");
            return;
        }

        try
        {
            // Load the PDF document
            Document pdfDoc = new Document(inputPdf);

            // Define the rectangle for the visible signature on page 1 (llx, lly, urx, ury)
            Rectangle rect = new Rectangle(100, 100, 250, 150);

            // Create a signature field, give it a name and add it to the form on page 1
            SignatureField sigField = new SignatureField(pdfDoc.Pages[1], rect)
            {
                PartialName = "Signature1"
            };
            pdfDoc.Form.Add(sigField, 1);

            // Prepare the PKCS#7 signature object (uses the .pfx file)
            PKCS7 pkcs7 = new PKCS7(pfxPath, pfxPassword)
            {
                Reason = "Document approval",
                Location = "New York",
                ContactInfo = "John Doe"
                // CustomAppearance can be configured here if a visual style is required
            };

            // Sign the field
            sigField.Sign(pkcs7);

            // Save the signed PDF
            pdfDoc.Save(outputPdf);

            Console.WriteLine($"Signed PDF saved to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
