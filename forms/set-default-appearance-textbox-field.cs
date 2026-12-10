// Set Default Appearance of a PDF TextBox Form Field
//
// Loads a PDF, finds the "city" text box form field, and changes its default appearance to
// Helvetica, size 10, orange color, then saves the document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Annotations; // DefaultAppearance
using Aspose.Pdf.Text;        // FontRepository

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document; the using block ensures proper disposal.
        using (Document doc = new Document(inputPath))
        {
            // Retrieve the form field named "city".
            var field = doc.Form["city"];
            if (field is TextBoxField cityField)
            {
                // Set DefaultAppearance to Helvetica, size 10, orange color (RGB 255,128,0).
                // Use the overload that accepts an Aspose.Pdf.Text.Font and a System.Drawing.Color.
                cityField.DefaultAppearance = new DefaultAppearance(
                    FontRepository.FindFont("Helvetica"),
                    10,
                    System.Drawing.Color.FromArgb(255, 128, 0) // orange
                );
            }
            else
            {
                Console.Error.WriteLine("Form field 'city' not found or is not a TextBoxField.");
            }

            // Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
