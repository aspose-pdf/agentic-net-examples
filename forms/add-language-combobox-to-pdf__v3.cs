// Add Language ComboBox to PDF
//
// Demonstrates how to create a PDF document, add a ComboBox form field named 'Language' with
// English, Spanish, and German options, set German as the default selection, and save the file.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "LanguageCombo2.pdf";

        using (Document doc = new Document())
        {
            // Add a blank page
            Page page = doc.Pages.Add();

            // Define the position and size of the combo box
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 600, 250, 630);

            // Create the combo box field
            ComboBoxField combo = new ComboBoxField(page, rect);
            combo.PartialName = "Language";

            // Populate items (Options collection is read‑only; use AddOption)
            combo.AddOption("English");
            combo.AddOption("Spanish");
            combo.AddOption("German");

            // Set default selection to "German" (selection is 1‑based)
            combo.Selected = 3;

            // Add the field to the form on page 1
            doc.Form.Add(combo, 1);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
