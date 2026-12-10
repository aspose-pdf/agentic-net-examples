// Set ComboBox Value and Tooltip in PDF Form
//
// Demonstrates loading a PDF, locating a ComboBox form field, adding an option if missing,
// selecting it, setting a tooltip via AlternateName, and saving the updated document.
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
        const string inputPath = "PreferencesTemplate.pdf";
        const string outputPath = "PreferencesFilled.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Retrieve the ComboBox field named "Theme"
            ComboBoxField themeCombo = doc.Form["Theme"] as ComboBoxField;
            if (themeCombo == null)
            {
                Console.Error.WriteLine("ComboBox field 'Theme' not found.");
                return;
            }

            // Ensure the desired option exists; add it if necessary
            bool hasLight = false;
            foreach (Option opt in themeCombo.Options)
            {
                if (opt.Name == "Light")
                {
                    hasLight = true;
                    break;
                }
            }
            if (!hasLight)
            {
                // AddOption(exportValue, displayName) – using the same string for both
                themeCombo.AddOption("Light");
            }

            // Select the "Light" option. Setting Value selects the matching option.
            themeCombo.Value = "Light";

            // Add a tooltip using the AlternateName property
            themeCombo.AlternateName = "Select the UI theme (Light/Dark)";

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved filled PDF to '{outputPath}'.");
    }
}
