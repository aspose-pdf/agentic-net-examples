// Set PDF Checkbox as Checked and Add Tooltip
//
// Demonstrates loading a PDF, locating a checkbox form field, marking it as checked, assigning a
// tooltip via the AlternateName property, and saving the updated document.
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
        const string inputPath = "SurveyData.pdf";
        const string outputPath = "SurveyDataCompleted.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Access the checkbox field named "Completed"
            if (doc.Form != null && doc.Form["Completed"] is CheckboxField checkBox)
            {
                // Mark the checkbox as checked
                checkBox.Checked = true;

                // Add a tooltip via the AlternateName property
                checkBox.AlternateName = "Survey completed";
            }
            else
            {
                Console.Error.WriteLine("Checkbox field 'Completed' not found.");
            }

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved updated PDF to '{outputPath}'.");
    }
}