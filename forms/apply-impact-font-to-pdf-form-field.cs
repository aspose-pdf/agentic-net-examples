// Apply Impact Font to PDF Form Field
//
// The example loads a PDF, retrieves the text box form field named "company", sets its
// DefaultAppearance to use the Impact font at size 9 in black, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // for System.Drawing.Color
using Aspose.Pdf;
using Aspose.Pdf.Forms;      // TextBoxField and other form types
using Aspose.Pdf.Annotations; // DefaultAppearance lives here

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string fieldName  = "company";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Retrieve the form field named "company"
                // Cast to TextBoxField to access DefaultAppearance
                var field = doc.Form[fieldName] as TextBoxField;
                if (field == null)
                {
                    Console.Error.WriteLine($"Field '{fieldName}' not found or not a text box.");
                }
                else
                {
                    // Apply Impact font, size 9, black color via DefaultAppearance
                    field.DefaultAppearance = new DefaultAppearance(
                        "Impact",          // font name
                        9,                  // font size
                        System.Drawing.Color.Black); // fully qualified to avoid ambiguity
                }

                // Save the modified PDF (same format, so no SaveOptions needed)
                doc.Save(outputPath);
            }

            Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
