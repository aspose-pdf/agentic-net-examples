// Disable Checkbox Field and Add Tooltip in PDF
//
// Demonstrates loading a PDF, locating a checkbox form field, unchecking it, setting a tooltip via
// the AlternateName property, and saving the modified document.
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
        const string inputPath = "OptionsForm.pdf";
        const string outputPath = "OptionsDisabled.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // The Form indexer returns a WidgetAnnotation; cast it to Field first
            Field? field = doc.Form["EnableFeature"] as Field;
            if (field == null)
            {
                Console.Error.WriteLine("Field 'EnableFeature' not found or is not a form field.");
                return;
            }

            // Ensure the field is a checkbox before accessing checkbox‑specific members
            if (field is CheckboxField checkBox)
            {
                // Uncheck the box
                checkBox.Checked = false;

                // Set a tooltip using the AlternateName property
                checkBox.AlternateName = "Feature is disabled. Enable to use.";
            }
            else
            {
                Console.Error.WriteLine("'EnableFeature' is not a checkbox field.");
                return;
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
