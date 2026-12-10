// Add Signature Field with Tooltip to PDF
//
// Demonstrates how to create a new PDF, add a signature form field named 'Approval', set its
// tooltip via AlternateName, and save the document as ApprovedSignature.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "ApprovedSignature.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page (pages are 1‑based)
            Page page = doc.Pages.Add();

            // Define the rectangle where the signature field will appear
            // Fully qualified type to avoid ambiguity with System.Drawing.Rectangle
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Create the signature field with the desired name and tooltip
            SignatureField sigField = new SignatureField(page, rect)
            {
                // Field name (PartialName) as required
                PartialName = "Approval",
                // Tooltip shown when hovering over the field (AlternateName)
                AlternateName = "Approve"
            };

            // Add the signature field to the document's form collection (page number is 1‑based)
            doc.Form.Add(sigField, 1);

            // OPTIONAL: If you have a certificate and want to apply a digital signature,
            // uncomment the following lines and provide a valid .pfx file and password.
            // var pkcs7 = new PKCS7("path/to/certificate.pfx", "pfxPassword");
            // pkcs7.ContactInfo = "john.doe@example.com";
            // pkcs7.Location    = "Head Office";
            // pkcs7.Reason      = "Document approved by John Doe";
            // sigField.Sign(pkcs7);

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with signature field saved to '{outputPath}'.");
    }
}
