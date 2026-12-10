// Create PDF with Checkboxes and Set Default Selections
//
// Demonstrates how to generate a PDF, add three checkbox form fields, set the checked state for
// specific boxes, and save the document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "FeatureSelection.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page to host the form fields
            Page page = doc.Pages.Add();

            // ---------- Checkbox: Feature1 (checked) ----------
            var rect1 = new Aspose.Pdf.Rectangle(50, 750, 70, 770);
            var cbFeature1 = new CheckboxField(page, rect1)
            {
                PartialName = "Feature1",
                Checked = true // Mark as checked
            };
            // Add the field to the document's AcroForm (page number is 1)
            doc.Form.Add(cbFeature1, 1);

            // ---------- Checkbox: Feature2 (unchecked) ----------
            var rect2 = new Aspose.Pdf.Rectangle(50, 720, 70, 740);
            var cbFeature2 = new CheckboxField(page, rect2)
            {
                PartialName = "Feature2",
                Checked = false // Unchecked
            };
            doc.Form.Add(cbFeature2, 1);

            // ---------- Checkbox: Feature3 (checked) ----------
            var rect3 = new Aspose.Pdf.Rectangle(50, 690, 70, 710);
            var cbFeature3 = new CheckboxField(page, rect3)
            {
                PartialName = "Feature3",
                Checked = true // Mark as checked
            };
            doc.Form.Add(cbFeature3, 1);

            // Save the PDF (no SaveOptions needed for PDF output)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with checkboxes saved to '{outputPath}'.");
    }
}