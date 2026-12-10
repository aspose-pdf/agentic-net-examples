// Set Checkbox Field and Tooltip in PDF Form
//
// Loads a PDF, finds a checkbox form field, checks it, assigns a tooltip via the AlternateName
// property, and saves the updated document.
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
        const string inputPath = "Options.pdf";
        const string outputPath = "OptionsLoggingEnabled.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Retrieve the checkbox field by its name
                CheckboxField checkBox = doc.Form["EnableLogging"] as CheckboxField;
                if (checkBox != null)
                {
                    // Mark the checkbox as checked
                    checkBox.Checked = true;

                    // Set a tooltip using the AlternateName property
                    checkBox.AlternateName = "Enable logging for debugging";
                }
                else
                {
                    Console.Error.WriteLine("Checkbox field 'EnableLogging' not found.");
                }

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Saved updated PDF to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}