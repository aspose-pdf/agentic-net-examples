// Set Font and Appearance for a PDF Form Field
//
// Loads a PDF, locates the Comic Sans MS font (fallback to Arial), sets the DefaultAppearance of
// the TextBoxField named "nameField" to 10‑point black, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // DefaultAppearance lives here
using Aspose.Pdf.Forms;      // Form field types (e.g., TextBoxField)
using Aspose.Pdf.Text;       // FontRepository and Font classes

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
            // Locate the font; fallback to a default if not found
            Aspose.Pdf.Text.Font comicFont = FontRepository.FindFont("Comic Sans MS");
            if (comicFont == null)
                comicFont = FontRepository.FindFont("Arial");

            // Access the form field named "nameField"
            // Cast to a concrete field type that supports DefaultAppearance (e.g., TextBoxField)
            var field = doc.Form["nameField"] as TextBoxField;
            if (field != null)
            {
                // Apply ComicSansMS, size 10, black color via DefaultAppearance
                // DefaultAppearance constructor expects (string fontName, double fontSize, System.Drawing.Color)
                string fontName = comicFont != null ? comicFont.FontName : "Arial";
                field.DefaultAppearance = new DefaultAppearance(fontName, 10, System.Drawing.Color.Black);
            }
            else
            {
                Console.Error.WriteLine("Form field 'nameField' not found or is not a TextBoxField.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
