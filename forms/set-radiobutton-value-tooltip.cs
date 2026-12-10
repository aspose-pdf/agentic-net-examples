// Set RadioButton Value and Tooltip in PDF Form
//
// Demonstrates loading a PDF, locating a RadioButtonField, setting its selected value, adding a
// tooltip via AlternateName, and saving the updated document.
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
        const string inputPath  = "SurveyTemplate.pdf";
        const string outputPath = "SurveyFilled.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Retrieve the radio button field by its name
            RadioButtonField satisfactionField = doc.Form["Satisfaction"] as RadioButtonField;
            if (satisfactionField == null)
            {
                Console.Error.WriteLine("RadioButtonField 'Satisfaction' not found.");
                return;
            }

            // Set the selected value
            satisfactionField.Value = "Satisfied";

            // Add a tooltip (alternate name) to the field
            satisfactionField.AlternateName = "Select your satisfaction level";

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Filled PDF saved to '{outputPath}'.");
    }
}