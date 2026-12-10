// Set Font, Size, and Color for a PDF TextBox Field
//
// Loads a PDF, locates a TextBox form field, applies Georgia 12‑pt purple font using
// DefaultAppearance, and saves the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Annotations; // Required for DefaultAppearance

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string fieldName = "state"; // name of the form field to modify

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Check if the form contains the requested field
            if (doc.Form.HasField(fieldName))
            {
                // Retrieve the field and ensure it is a TextBoxField
                if (doc.Form[fieldName] is TextBoxField textField)
                {
                    // Set DefaultAppearance: Georgia, 12 pt, purple colour
                    // DefaultAppearance lives in Aspose.Pdf.Annotations and expects a font name,
                    // size and a System.Drawing.Color.
                    textField.DefaultAppearance = new DefaultAppearance(
                        "Georgia",
                        12,
                        System.Drawing.Color.FromArgb(128, 0, 128) // purple
                    );
                }
                else
                {
                    Console.Error.WriteLine($"Field '{fieldName}' is not a TextBoxField.");
                }
            }
            else
            {
                Console.Error.WriteLine($"Form field '{fieldName}' not found.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
