// Add Comment Text Field to PDF with FormEditor
//
// Shows how to open an existing PDF using FormEditor, add a single‑line text field named "Comment"
// at the bottom of the first page, and save the modified document as Commented.pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Text; // for FontStyle enum

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "Commented.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // FormEditor implements IDisposable, so we wrap it in a using block.
        using (FormEditor editor = new FormEditor())
        {
            // Load the existing PDF.
            editor.BindPdf(inputPath);

            // Optional: define a default appearance for fields added after this point.
            editor.Facade = new FormFieldFacade
            {
                BorderColor = System.Drawing.Color.Black,
                BackgroundColor = System.Drawing.Color.White,
                TextColor = System.Drawing.Color.Black,
                BorderWidth = FormFieldFacade.BorderWidthThin,
                BorderStyle = FormFieldFacade.BorderStyleSolid,
                Alignment = FormFieldFacade.AlignLeft,
                Font = FontStyle.Helvetica,
                FontSize = 12F
            };

            // Add a single‑line text field named "Comment" on the first page.
            // Coordinates are in points (1/72 inch). The AddField overload expects float values.
            float llx = 50f;   // left margin
            float lly = 20f;   // bottom margin
            float urx = 550f;  // right margin (approx page width for A4)
            float ury = 50f;   // height of the field

            editor.AddField(FieldType.Text, "Comment", 1, llx, lly, urx, ury);

            // Apply the previously defined facade to the newly added field.
            editor.DecorateField("Comment");

            // Save the modified PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Comment field added and saved to '{outputPath}'.");
    }
}
