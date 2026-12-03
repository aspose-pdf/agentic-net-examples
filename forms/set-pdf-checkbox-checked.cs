using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath  = "SurveyForm.pdf";
        const string outputPath = "SurveyCompleted.pdf";
        const string fieldName  = "Agree";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the checkbox field by name
            if (doc.Form != null && doc.Form[fieldName] is CheckboxField checkBox)
            {
                // Set the checkbox to checked
                checkBox.Checked = true;
            }
            else
            {
                Console.Error.WriteLine($"Checkbox field '{fieldName}' not found.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Checkbox '{fieldName}' set to checked. Saved as '{outputPath}'.");
    }
}