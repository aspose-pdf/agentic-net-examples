// Add ListBox Field to PDF Form
//
// Shows how to open an existing PDF, insert a ListBox form field on a specific page using
// FormEditor, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "contract_form_v3.pdf";
        const string outputPath = "signatories_box.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // FormEditor implements IDisposable, so wrap it in a using block.
        using (FormEditor editor = new FormEditor())
        {
            // Load the existing PDF document.
            editor.BindPdf(inputPath);

            // Define the rectangle for the ListBox field (lower‑left X/Y, upper‑right X/Y).
            // Coordinates are expressed as floats.
            float llx = 100f;
            float lly = 500f;
            float urx = 300f;
            float ury = 550f;

            // Prepare an empty items collection – required before adding a ListBox or ComboBox.
            editor.Items = new string[0];

            // Add a ListBox field named "Signatories" on page 4.
            // Use AddField with FieldType.ListBox (no AddListBoxField method exists).
            editor.AddField(FieldType.ListBox, "Signatories", 4, llx, lly, urx, ury);

            // Save the modified PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"ListBox field added and saved to '{outputPath}'.");
    }
}
