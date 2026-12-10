// Create PDF with Grouped Yes/No Checkboxes
//
// Shows how to generate a PDF, add two checkbox fields (Yes and No) that share a logical group, set
// the Yes checkbox as checked, and save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "YesNoForm.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a page that will contain the form fields
            Page page = doc.Pages.Add();

            // Define a common group name for the checkboxes (optional, used for logical grouping)
            string groupName = "YesNoGroup";

            // Create the 'Yes' checkbox, position it on the page, and set it as checked
            CheckboxField yesCheck = new CheckboxField(page, new Aspose.Pdf.Rectangle(100, 700, 120, 720))
            {
                PartialName = groupName,   // logical group identifier
                Checked = true,            // mark this checkbox as selected
                ExportValue = "Yes",     // value exported when the form is submitted
                Name = "YesCheck"        // unique field name
            };

            // Create the 'No' checkbox, position it below the 'Yes' checkbox, and leave it unchecked
            CheckboxField noCheck = new CheckboxField(page, new Aspose.Pdf.Rectangle(100, 660, 120, 680))
            {
                PartialName = groupName,
                Checked = false,
                ExportValue = "No",
                Name = "NoCheck"
            };

            // Add the fields to the document's AcroForm (not to page.Annotations)
            doc.Form.Add(yesCheck, 1);
            doc.Form.Add(noCheck, 1);

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
