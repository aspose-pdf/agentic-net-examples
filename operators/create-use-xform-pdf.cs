// Create and Use XForm (Form XObject) in PDF
//
// Shows how to create a form XObject, add drawing operators wrapped with GSave/GRestore, register
// it in page resources, and place it on a page using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Operators), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Operators;

class Program
{
    static void Main()
    {
        const string outputPath = "output.pdf";

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a page to the document
            Page page = doc.Pages.Add();

            // ------------------------------------------------------------
            // 1. Create a new XForm (form XObject) associated with the page
            // ------------------------------------------------------------
            XForm xForm = XForm.CreateNewForm(page, doc);
            // Define the bounding box – use the same size as the page
            xForm.BBox = new Aspose.Pdf.Rectangle(0, 0, page.PageInfo.Width, page.PageInfo.Height);

            // ------------------------------------------------------------
            // 2. Add drawing operators to the XForm, wrapped with GSave/GRestore
            // ------------------------------------------------------------
            // Save graphics state
            xForm.Contents.Add(new GSave());

            // Draw a light‑gray rectangle (RGB 0.8,0.8,0.8)
            xForm.Contents.Add(new SetRGBColor(0.8f, 0.8f, 0.8f));
            // Rectangle at (100,500) with width 200 and height 100
            xForm.Contents.Add(new Re(100, 500, 200, 100));
            // Fill the rectangle
            xForm.Contents.Add(new Fill());

            // Restore graphics state
            xForm.Contents.Add(new GRestore());

            // ------------------------------------------------------------
            // 3. Register the XForm in the page resources
            // ------------------------------------------------------------
            page.Resources.Forms.Add(xForm);
            // The form receives an automatic name (e.g., "Fm0")
            string formName = xForm.Name;

            // ------------------------------------------------------------
            // 4. Place the XForm on the page content stream
            // ------------------------------------------------------------
            page.Contents.Add(new GSave());
            // Identity matrix – no transformation (optional, shown for clarity)
            page.Contents.Add(new ConcatenateMatrix(1, 0, 0, 1, 0, 0));
            // Invoke the XForm
            page.Contents.Add(new Do(formName));
            page.Contents.Add(new GRestore());

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
