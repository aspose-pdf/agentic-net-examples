// Add XForm to PDF Page and Wrap with GSave/GRestore
//
// The example loads an existing PDF, creates a form XObject (XForm) containing a blue rectangle,
// registers it in the page resources, and draws it on the page wrapped with GSave and GRestore
// operators before saving the document.
//
// Aspose.PDF for .NET 26.11.0 example (Operators), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Operators;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the source PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure there is at least one page to work with
            if (doc.Pages.Count == 0)
            {
                Console.Error.WriteLine("The document has no pages.");
                return;
            }

            // Get the first page (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[1];

            // Create a new XForm (form XObject) using the factory method
            XForm form = XForm.CreateNewForm(page, doc);
            // Define the bounding box of the form (left, bottom, right, top)
            form.BBox = new Aspose.Pdf.Rectangle(0, 0, 200, 100);

            // Build the content of the XForm – a solid blue rectangle
            // (Opacity cannot be set via low‑level operators; this example uses solid color)
            form.Contents.Add(new SetRGBColor(0, 0, 1)); // blue
            form.Contents.Add(new Re(0, 0, 200, 100));   // rectangle path
            form.Contents.Add(new Fill());

            // Register the XForm in the page's resources collection
            page.Resources.Forms.Add(form);
            string formName = form.Name; // automatically generated (e.g., "Fm0")

            // Insert the XForm into the page content stream wrapped with GSave / GRestore
            page.Contents.Add(new GSave());
            // Position the form – translate to (100, 500) in user space
            page.Contents.Add(new ConcatenateMatrix(1, 0, 0, 1, 100, 500));
            page.Contents.Add(new Do(formName));
            page.Contents.Add(new GRestore());

            // Save the modified PDF; the using block ensures the document stays alive
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with XForm to '{outputPath}'.");
    }
}