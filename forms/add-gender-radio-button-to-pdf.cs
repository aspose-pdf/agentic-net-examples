// Add Gender Radio Button Field to PDF
//
// Demonstrates how to create a new PDF document, add a radio button group for gender selection with
// "Male" and "Female" options, and save the file.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "GenderForm.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page to host the form field
            Page page = doc.Pages.Add();

            // Create a radio button group for Gender
            RadioButtonField genderField = new RadioButtonField(page);
            genderField.PartialName = "Gender";

            // Add the "Male" option with its bounds
            genderField.AddOption("Male", new Rectangle(110, 710, 130, 730));

            // Add the "Female" option with its bounds
            genderField.AddOption("Female", new Rectangle(110, 680, 130, 700));

            // Optionally set a default selection (1‑based index)
            genderField.Selected = 1; // selects "Male"

            // Add the radio button field to the document's form collection
            doc.Form.Add(genderField);

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
