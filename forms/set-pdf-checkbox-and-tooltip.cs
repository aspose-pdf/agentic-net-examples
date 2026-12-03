using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "FormC.pdf";
        const string outputPath = "FormCUpdated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF containing the form
        using (Document doc = new Document(inputPath))
        {
            // Retrieve the checkbox field named "Agree"
            CheckboxField agreeField = doc.Form["Agree"] as CheckboxField;
            if (agreeField == null)
            {
                Console.Error.WriteLine("Checkbox field 'Agree' not found.");
                return;
            }

            // Mark the checkbox as checked
            agreeField.Checked = true;

            // Add a tooltip using the AlternateName property
            agreeField.AlternateName = "I agree to the terms and conditions";

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}