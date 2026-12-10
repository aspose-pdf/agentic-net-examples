// Create PDF Form with TextBox, Checkbox, and ComboBox
//
// Demonstrates how to create a new PDF document, add AcroForm fields (a text box, a checkbox, and a
// combo box), set their default values, and save the file.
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
        const string outputPath = "LoginForm.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a single page to host the form fields
            Page page = doc.Pages.Add();

            // ----- TextBoxField: Username -----
            TextBoxField txtUser = new TextBoxField(page,
                new Aspose.Pdf.Rectangle(100, 700, 300, 720))
            {
                PartialName = "Username",
                Value = "" // default empty value
            };
            // Add the field to the document's AcroForm (not to page.Annotations)
            doc.Form.Add(txtUser, 1);

            // ----- CheckboxField: RememberMe -----
            CheckboxField chkRemember = new CheckboxField(page,
                new Aspose.Pdf.Rectangle(100, 650, 120, 670))
            {
                PartialName = "RememberMe",
                Checked = true // set the checkbox as checked
            };
            doc.Form.Add(chkRemember, 1);

            // ----- ComboBoxField: Role -----
            ComboBoxField cmbRole = new ComboBoxField(page,
                new Aspose.Pdf.Rectangle(100, 600, 300, 620))
            {
                PartialName = "Role"
            };
            // Define selectable items
            cmbRole.AddOption("Admin");
            cmbRole.AddOption("User");
            cmbRole.AddOption("Guest");
            // Select the default value (second option – "User")
            cmbRole.Selected = 2;
            doc.Form.Add(cmbRole, 1);

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF form saved to '{Path.GetFullPath(outputPath)}'.");
    }
}
