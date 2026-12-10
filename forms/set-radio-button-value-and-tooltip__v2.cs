// Set Radio Button Value and Tooltip in PDF Form
//
// Loads a PDF, selects a specific option in a radio button form field, adds a tooltip via the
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
        const string inputPath = "SurveyResults.pdf";
        const string outputPath = "SurveyResultsUpdated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Retrieve the radio button field by its name
            RadioButtonField radio = doc.Form["Satisfaction"] as RadioButtonField;
            if (radio == null)
            {
                Console.Error.WriteLine("RadioButtonField 'Satisfaction' not found.");
                return;
            }

            // Find the option whose display name is "VerySatisfied" and select it
            int selectedIndex = -1;
            foreach (Option opt in radio.Options)
            {
                if (opt.Name == "VerySatisfied")
                {
                    selectedIndex = opt.Index; // Index is 1‑based
                    break;
                }
            }

            if (selectedIndex != -1)
                radio.Selected = selectedIndex; // set the selected option (1‑based)
            else
                Console.Error.WriteLine("Option 'VerySatisfied' not found in the radio group.");

            // Add a tooltip using the AlternateName property
            radio.AlternateName = "User selected 'Very Satisfied'";

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}
