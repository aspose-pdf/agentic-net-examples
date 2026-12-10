// Set Default Appearance for PDF Form Field
//
// Loads a PDF, retrieves the TextBox form field named 'addressLine2', applies a Tahoma font (size
// 8) with brown color via DefaultAppearance, and saves the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using Aspose.Pdf;
using Aspose.Pdf.Forms;        // TextBoxField and other form types
using Aspose.Pdf.Annotations; // DefaultAppearance lives here

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Retrieve the form field named "addressLine2"
            // The indexer returns a WidgetAnnotation; cast it to Field.
            Field rawField = (Field)doc.Form["addressLine2"];
            if (rawField == null)
            {
                Console.Error.WriteLine("Field 'addressLine2' not found.");
                return;
            }

            // Ensure the field is a TextBoxField before applying appearance settings
            if (rawField is TextBoxField addressField)
            {
                // Configure the default appearance: Tahoma font, size 8, brown color
                addressField.DefaultAppearance = new DefaultAppearance(
                    "Tahoma",
                    8,
                    System.Drawing.Color.FromArgb(153, 102, 51) // brown (0.6,0.4,0.2)
                );
            }
            else
            {
                Console.Error.WriteLine("Field 'addressLine2' is not a TextBoxField.");
                return;
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with updated field appearance to '{outputPath}'.");
    }
}
