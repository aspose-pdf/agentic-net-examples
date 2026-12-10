// Create PDF with Signature Field and Tooltip
//
// Shows how to generate a new PDF, add a signature form field named 'Signature' with a tooltip, and
// save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "SignedDoc.pdf";

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a page to host the signature field
            Page page = doc.Pages.Add();

            // Define the rectangle for the signature field (llx, lly, urx, ury)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 600, 250, 650);

            // Create the signature field with name and tooltip (tooltip is set via AlternateName)
            SignatureField sigField = new SignatureField(page, rect)
            {
                PartialName = "Signature",
                AlternateName = "Sign here"
            };

            // Add the signature field to the document's form (position 1 on the page)
            doc.Form.Add(sigField, 1);

            // Save the PDF (unsigned – signing can be performed later using the core API)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
