// Set PDF Checkbox and Add Tooltip
//
// Loads a PDF, finds a checkbox form field named "Completed", marks it as checked, adds a tooltip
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
        const string inputPath = "Survey.pdf";
        const string outputPath = "SurveyCompleted2.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the checkbox field named "Completed"
            CheckboxField checkBox = doc.Form["Completed"] as CheckboxField;
            if (checkBox != null)
            {
                // Mark the checkbox as checked
                checkBox.Checked = true;

                // Add a tooltip via the AlternateName property
                checkBox.AlternateName = "Survey has been completed";
            }
            else
            {
                Console.Error.WriteLine("Checkbox field 'Completed' not found.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved updated PDF to '{outputPath}'.");
    }
}