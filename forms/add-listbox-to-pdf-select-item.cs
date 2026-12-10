// Add ListBox Form Field to PDF and Preselect an Option
//
// Creates a new PDF, adds a ListBox form field named 'Departments' with three options, selects the
// third option, and saves the document as DepartmentList.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "DepartmentList.pdf";

        using (Document doc = new Document())
        {
            // Add a blank page
            Page page = doc.Pages.Add();

            // Define the rectangle for the ListBox (llx, lly, urx, ury)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 600, 300, 650);

            // Create the ListBox form field
            ListBoxField listBox = new ListBoxField(page, rect);
            listBox.PartialName = "Departments";

            // Add items to the ListBox using AddOption (export value = display name)
            listBox.AddOption("Sales");
            listBox.AddOption("Marketing");
            listBox.AddOption("Support");

            // Select the third item – indices are 1‑based for ListBoxField
            // Use the single‑selection property 'Selected' (not SelectedItems, which is for multiselect fields)
            listBox.Selected = 3;

            // Add the ListBox to the document's form
            doc.Form.Add(listBox, 1);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
