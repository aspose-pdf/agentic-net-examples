// Create Grouped Checkboxes and Set Default Selection in PDF
//
// Demonstrates how to add multiple CheckboxField objects to a PDF form, set one as checked by
// default, and save the document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "GroupedCheck3.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page to host the checkboxes
            Page page = doc.Pages.Add();

            // Define positions for the three checkboxes (using fully qualified Rectangle to avoid ambiguity)
            Aspose.Pdf.Rectangle rectX = new Aspose.Pdf.Rectangle(100, 700, 120, 720);
            Aspose.Pdf.Rectangle rectY = new Aspose.Pdf.Rectangle(100, 650, 120, 670);
            Aspose.Pdf.Rectangle rectZ = new Aspose.Pdf.Rectangle(100, 600, 120, 620);

            // Create the checkbox fields
            CheckboxField cbX = new CheckboxField(doc, rectX) { PartialName = "OptionX", Checked = false };
            CheckboxField cbY = new CheckboxField(doc, rectY) { PartialName = "OptionY", Checked = true }; // this one is checked
            CheckboxField cbZ = new CheckboxField(doc, rectZ) { PartialName = "OptionZ", Checked = false };

            // Add the fields to the form on page 1
            doc.Form.Add(cbX, 1);
            doc.Form.Add(cbY, 1);
            doc.Form.Add(cbZ, 1);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}