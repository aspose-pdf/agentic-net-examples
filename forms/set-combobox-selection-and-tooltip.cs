// Set ComboBox Selection and Tooltip in PDF Form
//
// Loads a PDF form, selects (or adds) a specific option in a ComboBox field, sets a tooltip via the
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
        const string inputPath = "FormH.pdf";
        const string outputPath = "FormHUpdated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Retrieve the ComboBox field named "Level"
            ComboBoxField levelCombo = doc.Form["Level"] as ComboBoxField;
            if (levelCombo == null)
            {
                Console.Error.WriteLine("ComboBox 'Level' not found.");
                return;
            }

            const string desiredItem = "Advanced";

            // Determine if the desired item already exists and get its 1‑based index
            int selectedIndex = 0;
            foreach (Option opt in levelCombo.Options)
            {
                selectedIndex++;
                if (opt.Name == desiredItem)
                {
                    break; // found, selectedIndex now points to the existing option
                }
            }

            // If not found, add it and set the index to the newly added option
            if (selectedIndex == 0 || levelCombo.Options[selectedIndex - 1].Name != desiredItem)
            {
                levelCombo.AddOption(desiredItem);
                selectedIndex = levelCombo.Options.Count; // newly added option is last
            }

            // Select the desired option (1‑based index)
            levelCombo.Selected = selectedIndex;

            // Add a tooltip using the AlternateName property
            levelCombo.AlternateName = "Select the proficiency level";

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}
