// Set TextBoxField Appearance Using DefaultAppearance
//
// Loads a PDF, retrieves the TextBox form field named "username", and changes its font to Lucida
// Console, size to 9, and color to teal via the DefaultAppearance property, then saves the modified
// document.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Retrieve the form field named "username"
            TextBoxField usernameField = doc.Form["username"] as TextBoxField;

            if (usernameField != null)
            {
                // Set appearance via DefaultAppearance (font, size, colour)
                usernameField.DefaultAppearance = new DefaultAppearance(
                    "Lucida Console",
                    9,
                    System.Drawing.Color.Teal);
            }
            else
            {
                Console.Error.WriteLine("Form field 'username' not found or is not a TextBoxField.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
