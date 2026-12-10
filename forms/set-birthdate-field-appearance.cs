// Set Default Appearance of a PDF Form Field
//
// Loads a PDF, locates the 'birthDate' text box form field, and changes its default font to Calibri
// size 10 with a dark blue color before saving the document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Annotations; // Required for DefaultAppearance

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Retrieve the form field named "birthDate"
            var birthDateField = doc.Form["birthDate"] as TextBoxField;

            if (birthDateField != null)
            {
                // Set the default appearance: Calibri font, size 10, dark blue color
                birthDateField.DefaultAppearance = new DefaultAppearance(
                    "Calibri",
                    10,
                    System.Drawing.Color.FromArgb(0, 0, 128) // dark blue
                );
            }
            else
            {
                Console.Error.WriteLine("Form field 'birthDate' not found or not a TextBoxField.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
