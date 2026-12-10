// Set Radio Button Value and Tooltip in PDF Form
//
// Loads a PDF, finds a radio button field, selects the "Satisfied" option, adds a tooltip, and
// saves the updated document.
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
        const string inputPath = "Survey.pdf";
        const string outputPath = "SurveyCompleted.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Retrieve the radio button field by its name
            RadioButtonField radio = doc.Form["Satisfaction"] as RadioButtonField;

            if (radio != null)
            {
                // Find the index (1‑based) of the option named "Satisfied"
                int selectedIndex = -1;
                for (int i = 0; i < radio.Options.Count; i++)
                {
                    if (radio.Options[i].Name.Equals("Satisfied", StringComparison.OrdinalIgnoreCase))
                    {
                        selectedIndex = i + 1; // RadioButtonField.Selected is 1‑based
                        break;
                    }
                }

                if (selectedIndex > 0)
                {
                    radio.Selected = selectedIndex;
                }
                else
                {
                    Console.Error.WriteLine("Option 'Satisfied' not found in the radio button group.");
                }

                // Add a tooltip (hover text) to the field – use AlternateName
                radio.AlternateName = "User selected satisfaction level";
            }
            else
            {
                Console.Error.WriteLine("Radio button field 'Satisfaction' not found.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Completed PDF saved to '{outputPath}'.");
    }
}
