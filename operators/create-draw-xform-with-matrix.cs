// Create and Draw an XForm with a Transformation Matrix
//
// Demonstrates how to create a form XObject (XForm), add low‑level text operators to it, register
// it in page resources, and draw it on a PDF page using a ConcatenateMatrix transformation and the
// Do operator.
//
// Aspose.PDF for .NET 26.11.0 example (Operators), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;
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

        // Load the existing PDF document
        using (Document doc = new Document(inputPath))
        {
            // Ensure we have at least one page
            Page page = doc.Pages[1];

            // Add a dummy paragraph so that the page has a Font collection (required before adding fonts)
            page.Paragraphs.Add(new TextFragment(""));

            // Register a TrueType font (Arial) and obtain its resource name
            Font font = FontRepository.FindFont("Arial");
            page.Resources.Fonts.Add(font, out string fontResName);

            // Create an XForm (form XObject) – use the static factory method
            XForm xForm = XForm.CreateNewForm(page, doc);
            // Define the bounding box (dimensions) of the XForm
            xForm.BBox = new Aspose.Pdf.Rectangle(0, 0, 200, 100);

            // Build the content stream for the XForm using low‑level operators
            // Begin text
            xForm.Contents.Add(new BT());
            // Select the previously added font and set size
            xForm.Contents.Add(new SelectFont(fontResName, 12));
            // Position the text inside the form (10, 20 from the lower‑left corner of the form)
            xForm.Contents.Add(new MoveTextPosition(10, 20));
            // Show the text – the overload with Font encodes the string for the font
            xForm.Contents.Add(new ShowText("XForm Content", font));
            // End text
            xForm.Contents.Add(new ET());

            // Register the XForm in the page resources (Forms collection). The Name is generated automatically.
            page.Resources.Forms.Add(xForm);
            string xFormName = xForm.Name; // e.g., "Fm0"

            // Draw the XForm on the page using the Do operator with a transformation matrix
            page.Contents.Add(new GSave());
            // Translate the XForm to (50, 500) on the page
            page.Contents.Add(new ConcatenateMatrix(1, 0, 0, 1, 50, 500));
            // Invoke the XForm
            page.Contents.Add(new Do(xFormName));
            page.Contents.Add(new GRestore());

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
