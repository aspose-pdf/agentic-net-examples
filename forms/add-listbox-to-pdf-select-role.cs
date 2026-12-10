// Add ListBox Form Field to PDF and Preselect a Role
//
// Demonstrates how to create a PDF, add a ListBox form field with role options, set the default
// selected item, and save the document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "RoleList.pdf";

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a blank page to host the ListBox
            Page page = doc.Pages.Add();

            // Define the rectangle where the ListBox will appear (coordinates are in points)
            var rect = new Aspose.Pdf.Rectangle(100, 600, 200, 650);

            // Create the ListBox form field (ListBoxField) on the page
            var roleListBox = new ListBoxField(page, rect)
            {
                PartialName = "Roles"
            };

            // Add items to the ListBox using AddOption (export value = display name)
            roleListBox.AddOption("Admin");
            roleListBox.AddOption("User");
            roleListBox.AddOption("Guest");

            // Select the second item (index 2 in 1‑based indexing) – "User"
            // For single‑selection ListBox use the Selected property, not SelectedItems.
            roleListBox.Selected = 2;

            // Add the field to the document's AcroForm collection
            doc.Form.Add(roleListBox, 1);

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with ListBox saved to '{outputPath}'.");
    }
}
