// Set Checkbox Field and Tooltip in PDF Form
//
// Loads a PDF form, checks a checkbox field named "Recommend", adds a tooltip via the AlternateName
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
        const string inputPath = "FeedbackForm.pdf";
        const string outputPath = "FeedbackRecommend.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Get the checkbox field named "Recommend"
            CheckboxField recommendField = doc.Form["Recommend"] as CheckboxField;
            if (recommendField == null)
            {
                Console.Error.WriteLine("Checkbox field 'Recommend' not found.");
                return;
            }

            // Mark the checkbox as checked
            recommendField.Checked = true;

            // Add a tooltip using the AlternateName property
            recommendField.AlternateName = "Check if you would recommend this product";

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved updated PDF to '{outputPath}'.");
    }
}