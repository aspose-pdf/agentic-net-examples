// Set ComboBox Selection and Tooltip in PDF Form
//
// Loads a PDF, finds a ComboBox form field named "Theme", selects the "Dark" option, adds a tooltip
// via the AlternateName property, and saves the updated document.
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
        const string inputPath = "Preferences.pdf";
        const string outputPath = "PreferencesDarkUpdated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Retrieve the ComboBox form field named "Theme"
            ComboBoxField themeCombo = doc.Form["Theme"] as ComboBoxField;
            if (themeCombo == null)
            {
                Console.Error.WriteLine("ComboBox field 'Theme' not found in the document.");
                return;
            }

            // Find the 1‑based index of the option whose display name is "Dark"
            int darkIndex = -1;
            int currentIndex = 1; // Options collection is 1‑based
            foreach (Option opt in themeCombo.Options)
            {
                if (opt.Name == "Dark")
                {
                    darkIndex = currentIndex;
                    break;
                }
                currentIndex++;
            }

            if (darkIndex > 0)
            {
                // Set the selected option using the 1‑based Selected property
                themeCombo.Selected = darkIndex;
            }
            else
            {
                Console.Error.WriteLine("Option 'Dark' not found in ComboBox 'Theme'.");
            }

            // Add a tooltip using the AlternateName property
            themeCombo.AlternateName = "Select the desired theme";

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}
