// Add Language ComboBox to PDF
//
// Demonstrates how to create a PDF document, add a ComboBox form field named 'Language' with
// English, Spanish, and French options, set the default selection, and save the file.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string outputPath = "LanguageForm.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page to host the form field
            Page page = doc.Pages.Add();

            // Define the rectangle where the ComboBox will appear (llx, lly, urx, ury)
            Aspose.Pdf.Rectangle comboRect = new Aspose.Pdf.Rectangle(100, 600, 250, 620);

            // Create the ComboBox form field
            ComboBoxField languageCombo = new ComboBoxField(page, comboRect)
            {
                PartialName = "Language" // Field name
            };

            // Add items to the ComboBox using AddOption (export value = display name)
            languageCombo.AddOption("English");
            languageCombo.AddOption("Spanish");
            languageCombo.AddOption("French");

            // Select the first option (English). Indexing is 1‑based.
            languageCombo.Selected = 1;

            // Add the ComboBox to the document's form collection (position 1 is optional)
            doc.Form.Add(languageCombo, 1);

            // Save the PDF to the specified path
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with ComboBox saved to '{outputPath}'.");
    }
}
