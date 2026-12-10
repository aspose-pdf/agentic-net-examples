// Set Shipping ComboBox to Express in PDF Form
//
// Loads a PDF form, finds the 'Shipping' ComboBox field, sets its selected value to 'Express' and
// adds a tooltip via the AlternateName property, then saves the modified document.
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
        const string inputPath = "OrderForm.pdf";
        const string outputPath = "OrderFormExpress.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Locate the ComboBox field named "Shipping"
            if (doc.Form != null && doc.Form["Shipping"] is ComboBoxField comboBox)
            {
                // Set the selected item to "Express"
                comboBox.Value = "Express";

                // Add a tooltip via the AlternateName property
                comboBox.AlternateName = "Select shipping method: Express";
            }
            else
            {
                Console.Error.WriteLine("ComboBox field 'Shipping' not found.");
            }

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF to '{outputPath}'.");
    }
}