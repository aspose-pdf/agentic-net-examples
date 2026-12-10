// Change AcroForm Field Font to Helvetica
//
// Shows how to set the default appearance of a TextBoxField in an AcroForm to Helvetica (size 12,
// black) and save the modified PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // for DefaultAppearance
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "font_changed.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Retrieve the AcroForm field by its name (replace "myField" with the actual field name)
            var field = doc.Form["myField"] as TextBoxField;
            if (field != null)
            {
                // Change the field's default appearance to Helvetica (size 12, black color)
                field.DefaultAppearance = new DefaultAppearance("Helvetica", 12, System.Drawing.Color.Black);
            }
            else
            {
                Console.WriteLine("Field 'myField' not found or not a TextBoxField.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Font-changed PDF saved to '{outputPath}'.");
    }
}
