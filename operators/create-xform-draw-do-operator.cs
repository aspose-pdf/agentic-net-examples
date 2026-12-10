// Create XForm and Render with Do Operator
//
// Demonstrates how to create a Form XObject (XForm), draw graphics into it using low‑level PDF
// operators, register it as a resource, and render it on a page with the Do operator.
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

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page (pages are 1‑based)
            Page page = doc.Pages.Add();

            // Create an XForm (Form XObject) using the factory method
            XForm form = XForm.CreateNewForm(page, doc);
            // Define the bounding box of the form (lower‑left x,y and upper‑right x,y)
            form.BBox = new Aspose.Pdf.Rectangle(0, 0, 200, 200);

            // Draw a light‑gray rectangle inside the XForm using low‑level operators
            // Set fill color to light gray (RGB 0.9,0.9,0.9)
            form.Contents.Add(new SetRGBColor(0.9f, 0.9f, 0.9f));
            // Rectangle operator: Re(x, y, width, height)
            form.Contents.Add(new Re(0, 0, 200, 200));
            // Fill the rectangle
            form.Contents.Add(new Fill());
            // Optional: draw a black border around the same rectangle
            form.Contents.Add(new SetRGBColor(0, 0, 0));
            form.Contents.Add(new Re(0, 0, 200, 200));
            form.Contents.Add(new Stroke());

            // Register the XForm in the page resources. The collection assigns a name (e.g., "Fm0").
            page.Resources.Forms.Add(form);
            string formName = form.Name; // retrieve the generated resource name

            // Use the Do operator to draw the XForm on the page
            // GSave/GRestore preserve the graphics state; ConcatenateMatrix positions the form.
            page.Contents.Add(new GSave());
            page.Contents.Add(new ConcatenateMatrix(1, 0, 0, 1, 100, 500)); // translate to (100,500)
            page.Contents.Add(new Do(formName));
            page.Contents.Add(new GRestore());

            // Save the resulting PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with XForm saved to '{outputPath}'.");
    }
}
