// Add Signature Field with Tooltip to PDF
//
// Demonstrates how to create a PDF, add a signature form field named 'Approval', set a tooltip via
// the AlternateName property, and save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "DocumentApproved.pdf";

        // Create a new PDF document
        using (var doc = new Document())
        {
            // Add a blank page (default size)
            Page page = doc.Pages.Add();

            // Define the rectangle where the signature field will appear
            // (llx, lly, urx, ury) in points
            Rectangle sigRect = new Rectangle(100, 600, 300, 650);

            // Create the signature field
            SignatureField sigField = new SignatureField(doc, sigRect)
            {
                Name = "Approval",                     // field name
                AlternateName = "Approve document"     // tooltip text
            };

            // Add the signature field to the form on page 1
            doc.Form.Add(sigField, 1);

            // ------------------------------------------------------------
            // OPTIONAL: configure signing parameters (Reason, Location, ContactInfo)
            // These properties belong to the PKCS7 signature object, not the field.
            // Uncomment and provide a real .pfx file when you need to actually sign.
            // ------------------------------------------------------------
            // var pkcs = new PKCS7("path/to/certificate.pfx", "pfxPassword")
            // {
            //     Reason = "Document approved",
            //     Location = "Head Office",
            //     ContactInfo = "contact@example.com"
            // };
            // sigField.Sign(pkcs);

            // Save the PDF with the signature field
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with signature field saved to '{outputPath}'.");
    }
}
