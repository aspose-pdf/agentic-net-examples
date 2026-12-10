// Create XForm and Place on PDF Page
//
// Demonstrates how to create a Form XObject (XForm) with Aspose.Pdf, define its drawing using PDF
// operators, register it in the page resources, and render it on a PDF page.
//
// Aspose.PDF for .NET 26.11.0 example (Operators), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Operators;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "output.pdf";

        using (var doc = new Document())
        {
            // Add a blank page to the document
            Page page = doc.Pages.Add();

            // ------------------------------------------------------------
            // 1. Create a new XForm (Form XObject)
            // ------------------------------------------------------------
            // The factory method requires the current page and the document.
            XForm xform = XForm.CreateNewForm(page, doc);
            // Define the bounding box (size) of the XForm. Width = 200, Height = 100.
            xform.BBox = new Aspose.Pdf.Rectangle(0, 0, 200, 100);

            // ------------------------------------------------------------
            // 2. Build the content stream of the XForm using PDF operators.
            //    Here we draw a simple filled light‑gray rectangle.
            // ------------------------------------------------------------
            xform.Contents.Add(new SetRGBColor(0.9f, 0.9f, 0.9f)); // fill colour (light gray)
            xform.Contents.Add(new Re(0, 0, 200, 100));            // rectangle path
            xform.Contents.Add(new Fill());                       // fill the path

            // ------------------------------------------------------------
            // 3. Register the XForm in the page resources.
            // ------------------------------------------------------------
            page.Resources.Forms.Add(xform);
            string formName = xform.Name; // e.g. "Fm0"

            // ------------------------------------------------------------
            // 4. Place the XForm on the page using the Do operator.
            //    GSave / ConcatenateMatrix / Do / GRestore ensures the form is
            //    drawn at the desired position without affecting other content.
            // ------------------------------------------------------------
            page.Contents.Add(new GSave());
            // Position the form at (100, 500) points from the lower‑left corner.
            page.Contents.Add(new ConcatenateMatrix(1, 0, 0, 1, 100, 500));
            page.Contents.Add(new Do(formName));
            page.Contents.Add(new GRestore());

            // ------------------------------------------------------------
            // 5. (Optional) Add a text fragment so the page contains a font
            //    resource – required only if you later use text operators.
            // ------------------------------------------------------------
            page.Paragraphs.Add(new TextFragment("XForm example"));

            // Save the PDF document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with XForm saved to '{outputPath}'.");
    }
}
