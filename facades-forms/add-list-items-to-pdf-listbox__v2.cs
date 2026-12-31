// Populate ListBox Field in PDF Form
//
// Loads a PDF form, locates the "Roles" ListBox field, clears existing options, adds "Admin",
// "User", and "Guest" items, sets a default selection, and saves the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "application_form_v5.pdf";
        const string outputPath = "roles.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document pdfDoc = new Document(inputPath);

        // Verify that the ListBox field "Roles" exists
        if (!pdfDoc.Form.HasField("Roles"))
        {
            Console.Error.WriteLine("ListBox field 'Roles' not found.");
            return;
        }

        // Retrieve the field and cast it to ListBoxField
        var listBox = pdfDoc.Form["Roles"] as ListBoxField;
        if (listBox == null)
        {
            Console.Error.WriteLine("'Roles' field is not a ListBox.");
            return;
        }

        // Remove any existing options
        var existingNames = new System.Collections.Generic.List<string>();
        foreach (var opt in listBox.Options)
            existingNames.Add(opt.Name);
        foreach (var name in existingNames)
            listBox.DeleteOption(name);

        // Add the required items
        string[] items = { "Admin", "User", "Guest" };
        foreach (var item in items)
            listBox.AddOption(item);

        // Optionally set a default selection (first item, 1‑based index)
        if (listBox.Options.Count > 0)
            listBox.Selected = 1;

        // Save the modified PDF
        pdfDoc.Save(outputPath);

        Console.WriteLine($"Modified PDF saved as '{outputPath}'.");
    }
}
