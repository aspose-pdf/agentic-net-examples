// Set Radio Button Value in PDF Form
//
// Demonstrates loading a PDF, locating a radio button form field, setting its selected value, and
// saving the updated document using Aspose.Pdf.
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
        const string inputPath = "ContactForm.pdf";
        const string outputPath = "ContactMethodChosen.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Get the radio button field named "ContactMethod"
            RadioButtonField radio = doc.Form["ContactMethod"] as RadioButtonField;
            if (radio == null)
            {
                Console.Error.WriteLine("Radio button field 'ContactMethod' not found.");
                return;
            }

            // Set the selected option by its export value (string)
            radio.Value = "Email"; // "Selected" expects an int (1‑based index), use Value for string

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved updated PDF to '{outputPath}'.");
    }
}
