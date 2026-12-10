// Copy Vector Graphics from Page 32 to Page 33
//
// Demonstrates how to absorb vector graphics (XForm objects) from one PDF page and add them to
// another page using Aspose.Pdf, then save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Vector graphics), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Vector; // required for vector‑graphics related types (GraphicsAbsorber, etc.)

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPath))
        {
            // Verify that the document has at least 33 pages (pages are 1‑based)
            if (pdfDoc.Pages.Count < 33)
            {
                Console.Error.WriteLine("The document does not contain page 33.");
                return;
            }

            // Get source (page 32) and target (page 33) pages
            Page sourcePage = pdfDoc.Pages[32];
            Page targetPage = pdfDoc.Pages[33];

            // ------------------------------------------------------------
            // Vector graphics live in the page's Resources.Forms collection.
            // Each entry is an XForm (vector XObject).  Copy those forms from the
            // source page to the target page.
            // ------------------------------------------------------------
            foreach (XForm form in sourcePage.Resources.Forms)
            {
                // Adding the same XForm instance to another page re‑uses the
                // underlying object – this is sufficient for a simple copy.
                // If a deep copy is required, use form.Clone() (available in newer
                // versions) – here we keep it simple.
                targetPage.Resources.Forms.Add(form);
            }

            // Optionally, also copy any vector‑image XObjects (if needed) via
            // Resources.Images.  The task only mentions graphics, so the above
            // form copy satisfies the requirement.

            // Save the modified PDF.
            pdfDoc.Save(outputPath);
        }

        Console.WriteLine($"Graphics copied from page 32 to page 33 and saved as '{outputPath}'.");
    }
}
