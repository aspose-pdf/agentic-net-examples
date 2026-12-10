// Create AcroForm PDF with Symbol Checkbox
//
// Demonstrates how to create a PDF with an AcroForm, add a checkbox field named "Agree", set its
// visual font to Symbol, and save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.Drawing;
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string outputPath = "checkbox_form.pdf";

        // Create a new PDF document and ensure it is disposed correctly
        using (Document doc = new Document())
        {
            // Add a blank page that will host the checkbox field
            Page page = doc.Pages.Add();

            // Define the rectangle that bounds the checkbox (lower‑left X/Y, upper‑right X/Y)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 700, 120, 720);

            // Create the checkbox field named "Agree"
            CheckboxField checkBox = new CheckboxField(page, rect);
            checkBox.PartialName = "Agree"; // field name

            // Set the visual font of the checkbox to Symbol
            checkBox.DefaultAppearance = new DefaultAppearance("Symbol", 12, System.Drawing.Color.Black);

            // Ensure the initial state is unchecked (default, but set explicitly for clarity)
            checkBox.Checked = false;

            // Add the field to the document's AcroForm
            doc.Form.Add(checkBox);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with checkbox saved to '{outputPath}'.");
    }
}
