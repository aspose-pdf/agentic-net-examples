// Set ComboBox Selection in PDF Form
//
// Demonstrates loading a PDF, locating a ComboBox form field by name, setting its selected value,
// and saving the modified document.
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
        const string outputPath = "PreferencesDark.pdf";
        const string comboName = "Theme";
        const string selectedValue = "Dark";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the ComboBox form field by its name
            ComboBoxField comboBox = doc.Form[comboName] as ComboBoxField;

            if (comboBox == null)
            {
                Console.Error.WriteLine($"ComboBox field '{comboName}' not found.");
            }
            else
            {
                // Set the selected item by assigning the export value (or display name)
                // The Value property selects the option whose export value matches the string.
                comboBox.Value = selectedValue;
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF to '{outputPath}'.");
    }
}
