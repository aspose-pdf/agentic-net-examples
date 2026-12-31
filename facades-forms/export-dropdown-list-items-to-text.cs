// Bind PDF with FormEditor and Export ComboBox Items to Text File
//
// Demonstrates how to bind a PDF using FormEditor, locate a ComboBox field named "Language", and
// write its list items to a plain‑text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";   // source PDF containing the form
        const string boundPdfPath = "bound.pdf";   // PDF after binding (optional)
        const string outputTxtPath = "languages.txt"; // file to write the dropdown items

        // ------------------------------------------------------------
        // Ensure a PDF with a "Language" ComboBox exists (self‑contained example)
        // ------------------------------------------------------------
        if (!File.Exists(inputPdfPath))
        {
            // Create a minimal PDF with one page and a ComboBox field named "Language"
            var placeholder = new Document();
            var page = placeholder.Pages.Add();

            // Define the rectangle where the field will be placed (llx, lly, urx, ury)
            var rect = new Rectangle(100, 700, 300, 720);

            // Create the ComboBox (dropdown) field – this is the correct class for a dropdown
            var languageCombo = new ComboBoxField(page, rect)
            {
                PartialName = "Language"
            };

            // Add some sample options using AddOption (Option has no public ctor)
            languageCombo.AddOption("English");
            languageCombo.AddOption("Spanish");
            languageCombo.AddOption("French");
            languageCombo.AddOption("German");

            // Add the field to the document form
            placeholder.Form.Add(languageCombo, 1);

            // Save the placeholder PDF so the rest of the demo can work
            placeholder.Save(inputPdfPath);
        }

        // ------------------------------------------------------------
        // 1. Bind the PDF with FormEditor (pre‑pares the form for editing)
        // ------------------------------------------------------------
        var formEditor = new FormEditor();
        formEditor.BindPdf(inputPdfPath);
        formEditor.Save(boundPdfPath);   // creates a copy that can be edited later
        formEditor.Close();

        // ------------------------------------------------------------
        // 2. Load the bound PDF as a Document to read the form fields
        // ------------------------------------------------------------
        using (var pdfDoc = new Document(boundPdfPath))
        {
            // Find the ComboBox (dropdown) named "Language"
            ComboBoxField? languageField = null;
            foreach (Field field in pdfDoc.Form)
            {
                if (field.PartialName.Equals("Language", StringComparison.OrdinalIgnoreCase) &&
                    field is ComboBoxField combo)
                {
                    languageField = combo;
                    break;
                }
            }

            if (languageField == null)
            {
                Console.WriteLine("Language dropdown not found.");
                return;
            }

            // ------------------------------------------------------------
            // 3. Export each list item (display text) to the text file
            // ------------------------------------------------------------
            using (var writer = new StreamWriter(outputTxtPath, false))
            {
                foreach (Option option in languageField.Options)
                {
                    // Option.Name holds the visible text of the item
                    writer.WriteLine(option.Name);
                }
            }

            Console.WriteLine($"Exported {languageField.Options.Count} language items to '{outputTxtPath}'.");
        }
    }
}
