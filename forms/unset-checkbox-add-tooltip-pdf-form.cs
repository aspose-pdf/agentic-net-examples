// Unset Checkbox and Add Tooltip to PDF Form
//
// Loads a PDF, accesses a checkbox form field, clears its checked state, sets a tooltip via the
// AlternateName property, and saves the updated document.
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
        const string inputPath  = "OptionsTemplate.pdf";
        const string outputPath = "OptionsUpdated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the checkbox field by its name
            CheckboxField chk = doc.Form["EnableFeatureX"] as CheckboxField;
            if (chk == null)
            {
                Console.Error.WriteLine("Checkbox field 'EnableFeatureX' not found.");
                return;
            }

            // Set the checkbox to unchecked
            chk.Checked = false;

            // Add a tooltip via the AlternateName property
            chk.AlternateName = "Enable Feature X (currently disabled)";

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}