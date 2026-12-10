// Add Department ComboBox Form Field to PDF
//
// Demonstrates how to create a PDF document, add a ComboBox form field with predefined options, set
// a default selection, and save the file using Aspose.PDF for .NET.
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
        const string outputPath = "DepartmentChoice.pdf";

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a blank page
            Page page = doc.Pages.Add();

            // Define the rectangle for the ComboBox (lower-left x, lower-left y, upper-right x, upper-right y)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 250, 530);

            // Create the ComboBox form field
            ComboBoxField combo = new ComboBoxField(page, rect);
            combo.PartialName = "Department";

            // Add items to the ComboBox using AddOption (export value = display name)
            combo.AddOption("HR");
            combo.AddOption("Finance");
            combo.AddOption("IT");

            // Select the default item (1‑based index). "IT" is the 3rd option.
            combo.Selected = 3;

            // Add the ComboBox to the document's form collection (page annotation is handled internally)
            doc.Form.Add(combo, 1);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
