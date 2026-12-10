// Set ComboBox Selection and Tooltip in PDF Form
//
// Loads a PDF, finds a ComboBox form field, ensures the option "Item3" exists, selects it, adds a
// tooltip via the AlternateName property, and saves the updated document.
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
        const string inputPath = "FormD.pdf";
        const string outputPath = "FormDUpdated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Locate the ComboBox field named "Selection"
            if (doc.Form != null && doc.Form["Selection"] is ComboBoxField comboBox)
            {
                // Ensure the desired option exists; add it if necessary
                bool hasItem3 = false;
                foreach (Option opt in comboBox.Options)
                {
                    if (opt.Name == "Item3" || opt.Value == "Item3")
                    {
                        hasItem3 = true;
                        break;
                    }
                }
                if (!hasItem3)
                {
                    // AddOption(exportValue, displayName) – using same string for both
                    comboBox.AddOption("Item3");
                }

                // Select "Item3" – can be done via Value or Selected (1‑based index)
                comboBox.Value = "Item3"; // sets the selected item by export value

                // Add a tooltip via the AlternateName property
                comboBox.AlternateName = "Select Item3 from the list";
            }
            else
            {
                Console.Error.WriteLine("ComboBox field 'Selection' not found.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}
