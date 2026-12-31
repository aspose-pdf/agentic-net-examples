// Add Text Field to PDF Using FormEditor
//
// Shows how to open an existing PDF with Aspose.Pdf's FormEditor, place a new single‑line text
// field at given coordinates, optionally style it, and save the modified file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "Modified.pdf";

        // Verify source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPath}");
            return;
        }

        try
        {
            // FormEditor is the facade for form manipulation.
            using (FormEditor editor = new FormEditor())
            {
                // Bind the existing PDF
                editor.BindPdf(inputPath);

                // Define the rectangle where the new text field will be placed.
                // Coordinates are in points (1/72 inch) and use 1‑based page indexing.
                float llx = 100f; // lower‑left X
                float lly = 500f; // lower‑left Y
                float urx = 300f; // upper‑right X
                float ury = 520f; // upper‑right Y

                // Add a new single‑line text field.
                // Signature: AddField(FieldType, string name, int page, float llx, float lly, float urx, float ury)
                editor.AddField(FieldType.Text, "NewTextField", 1, llx, lly, urx, ury);

                // Optional: decorate the field (border, background, font, etc.)
                // These properties expect System.Drawing.Color, so fully qualify to avoid ambiguity.
                editor.Facade.BorderColor = System.Drawing.Color.Black;
                editor.Facade.BackgroundColor = System.Drawing.Color.White;
                editor.Facade.TextColor = System.Drawing.Color.Black;
                editor.DecorateField("NewTextField");

                // Save the modified PDF.
                editor.Save(outputPath);
            }

            Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
