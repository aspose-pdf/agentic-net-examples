// Create PDF with Signature Field and Tooltip
//
// Demonstrates how to generate a PDF, add a signature form field named 'Approval', set a tooltip,
// and save the document as ApprovedSignature.pdf.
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

            // Define the signature field rectangle (fully qualified to avoid ambiguity)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Create the signature field on the page (constructor takes only page and rectangle)
            SignatureField sigField = new SignatureField(page, rect);

            // Set the field name (PartialName) and tooltip (AlternateName)
            sigField.PartialName = "Approval";
            sigField.AlternateName = "Approve document"; // tooltip shown on hover

            // Add the signature field to the document's form collection (page number is 1‑based)
            doc.Form.Add(sigField, page.Number);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with signature field saved to '{outputPath}'.");
    }
}
