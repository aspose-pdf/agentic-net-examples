// Set Form Field Default Appearance (Font, Size, Color)
//
// Loads a PDF, accesses a text box form field named "accountNumber", and sets its DefaultAppearance
// to use the Symbol font, size 10, and magenta color before saving the document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // needed for System.Drawing.Color
using Aspose.Pdf;
using Aspose.Pdf.Forms;          // Form field types (TextBoxField, etc.)
using Aspose.Pdf.Annotations;    // DefaultAppearance and other annotation types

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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Retrieve the form field named "accountNumber"
            // It is expected to be a TextBoxField; cast accordingly
            TextBoxField accountField = doc.Form["accountNumber"] as TextBoxField;

            if (accountField != null)
            {
                // Set DefaultAppearance: Symbol font, size 10, magenta color
                // Fully qualify System.Drawing.Color to avoid ambiguity with Aspose.Pdf.Color
                accountField.DefaultAppearance = new DefaultAppearance(
                    "Symbol",          // font name
                    10,                 // font size
                    System.Drawing.Color.Magenta // magenta color
                );
            }
            else
            {
                Console.WriteLine("Form field 'accountNumber' not found or not a TextBoxField.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
