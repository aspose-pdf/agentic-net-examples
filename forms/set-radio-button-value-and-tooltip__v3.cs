// Set Radio Button Value and Tooltip in PDF Form
//
// Demonstrates loading a PDF form, selecting a radio button option, adding a tooltip via the
// AlternateName property, and saving the updated document.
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
        const string inputPath  = "FormB.pdf";
        const string outputPath = "FormBUpdated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF form inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Retrieve the radio button field named "Choice"
            RadioButtonField radio = doc.Form["Choice"] as RadioButtonField;
            if (radio == null)
            {
                Console.Error.WriteLine("Radio button field 'Choice' not found.");
                return;
            }

            // Set the selected option to "Option2" using the Value property (string)
            radio.Value = "Option2";

            // Add a tooltip via the AlternateName property
            radio.AlternateName = "Select Option 2";

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated form saved to '{outputPath}'.");
    }
}
