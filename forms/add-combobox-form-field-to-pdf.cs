// Add ComboBox Form Field to PDF
//
// Demonstrates how to create a PDF, insert a ComboBox form field named 'Department' with options,
// pre‑select an item, and save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        // Create a new PDF document
        Document doc = new Document();
        // Add a blank page (required before placing a form field)
        doc.Pages.Add();

        // Define the rectangle where the ComboBox will appear (llx, lly, urx, ury)
        var rect = new Aspose.Pdf.Rectangle(100, 700, 250, 730);

        // Create the ComboBox field on the first page
        ComboBoxField departmentCombo = new ComboBoxField(doc.Pages[1], rect);
        departmentCombo.PartialName = "Department";

        // Add items to the ComboBox using AddOption (export value = display name)
        departmentCombo.AddOption("HR");
        departmentCombo.AddOption("IT");
        departmentCombo.AddOption("Finance");

        // Pre‑select "IT" – selection is 1‑based, so index 2 selects the second option
        departmentCombo.Selected = 2;

        // Add the ComboBox to the document's form collection (page index is optional but kept for clarity)
        doc.Form.Add(departmentCombo, 1);

        // Save the PDF
        doc.Save("DepartmentForm.pdf");

        Console.WriteLine("PDF with ComboBox saved as 'DepartmentForm.pdf'.");
    }
}
