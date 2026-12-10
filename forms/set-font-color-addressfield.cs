// Change Font and Color of a PDF Form TextBox Field
//
// Loads a PDF, accesses the TextBox form field named "addressField", sets its default appearance to
// Arial 12pt blue, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // for System.Drawing.Color
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Annotations; // DefaultAppearance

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

        using (Document doc = new Document(inputPath))
        {
            // Retrieve the form field named "addressField"
            TextBoxField addressField = doc.Form["addressField"] as TextBoxField;
            if (addressField == null)
            {
                Console.Error.WriteLine("addressField not found or not a TextBoxField.");
                return;
            }

            // Set the default appearance: Arial, size 12, blue color
            // DefaultAppearance expects System.Drawing.Color, so fully qualify it to avoid ambiguity.
            addressField.DefaultAppearance = new DefaultAppearance("Arial", 12, System.Drawing.Color.Blue);

            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
