// Change PDF Form Field Text Color and Style
//
// Loads a PDF, locates a text box form field, sets its text color to blue, adds a light‑gray
// background and a thin border, then saves the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;
using Aspose.Pdf.Annotations; // Border, DefaultAppearance
// System.Drawing is still referenced for colour values, but we fully qualify the type to avoid ambiguity.

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "ColorUpdated.pdf";
        const string fieldName = "Header";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document.
            Document pdf = new Document(inputPath);

            // Retrieve the form field named "Header".
            // It is assumed to be a text box; adjust the cast if the field type differs.
            var field = pdf.Form[fieldName] as TextBoxField;
            if (field == null)
            {
                Console.Error.WriteLine($"Form field '{fieldName}' not found or not a text box.");
                return;
            }

            // Change the text colour to blue. DefaultAppearance expects a System.Drawing.Color.
            field.DefaultAppearance = new DefaultAppearance("Helvetica", 12, System.Drawing.Color.Blue);

            // Optional decoration: light‑gray background and a thin border.
            field.Characteristics.Background = System.Drawing.Color.LightGray; // background colour
            // You can also set the border colour if desired:
            // field.Characteristics.Border = System.Drawing.Color.Black;
            field.Border = new Border(field) { Width = 1 };

            // Save the modified PDF.
            pdf.Save(outputPath);

            Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
