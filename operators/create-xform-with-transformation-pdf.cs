// Create and Place XForm with Transformation in PDF
//
// Demonstrates how to create a form XObject (XForm), add drawing operators to its content, register
// it in page resources, and place it on a page using a transformation matrix before saving the PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Operators), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Operators;

class Program
{
    static void Main()
    {
        const string output = "output.pdf";
        using (Document doc = new Document())
        {
            // Add a blank page.
            Page page = doc.Pages.Add();

            // ------------------------------------------------------------
            // 1. Create a new XForm (form XObject) using the factory method.
            // ------------------------------------------------------------
            XForm form = XForm.CreateNewForm(page, doc);
            // Define the form's bounding box – 200 x 200 points.
            form.BBox = new Rectangle(0, 0, 200, 200);

            // ------------------------------------------------------------
            // 2. Populate the form's content stream with drawing operators.
            //    Here we draw a simple red rectangle.
            // ------------------------------------------------------------
            form.Contents.Add(new SetRGBColor(1, 0, 0)); // Red color
            form.Contents.Add(new Re(10, 10, 180, 180)); // Rectangle path
            form.Contents.Add(new Fill());               // Fill the path

            // ------------------------------------------------------------
            // 3. Register the form in the page resources. The Add method
            //    assigns a unique name (e.g., "Fm0") which we later use.
            // ------------------------------------------------------------
            page.Resources.Forms.Add(form);
            string formName = form.Name; // e.g., "Fm0"

            // ------------------------------------------------------------
            // 4. Place the XForm on the page using the Do operator.
            //    Apply a transformation matrix that scales to 50% and
            //    translates the form to (100, 100).
            // ------------------------------------------------------------
            page.Contents.Add(new GSave());
            page.Contents.Add(new ConcatenateMatrix(0.5, 0, 0, 0.5, 100, 100));
            page.Contents.Add(new Do(formName));
            page.Contents.Add(new GRestore());

            // Save the PDF.
            doc.Save(output);
        }

        Console.WriteLine($"PDF saved as '{output}'.");
    }
}
