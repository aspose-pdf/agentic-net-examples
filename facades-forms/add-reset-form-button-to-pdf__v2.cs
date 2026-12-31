// Add Reset Button to PDF Form Using FormEditor
//
// Shows how to bind an existing PDF, add a push‑button field on page 2 that resets the entire form,
// customize its appearance, attach JavaScript, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "source.pdf";
        const string outputPath = "output005.pdf";

        if (!System.IO.File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // FormEditor implements IDisposable, use a using block
        using (var editor = new FormEditor())
        {
            // Load the existing PDF
            editor.BindPdf(inputPath);

            // Button rectangle (lower‑left X/Y, upper‑right X/Y)
            float llx = 80f, lly = 400f, urx = 180f, ury = 440f;

            // Add a push‑button field on page 2 (reset button)
            editor.AddField(FieldType.PushButton, "ResetForm", 2, llx, lly, urx, ury);

            // Configure visual appearance via the facade
            editor.Facade.Caption = "Reset";
            editor.Facade.BorderColor = System.Drawing.Color.Black;
            editor.Facade.BackgroundColor = System.Drawing.Color.LightGray;
            editor.Facade.TextColor = System.Drawing.Color.Black;
            editor.Facade.BorderWidth = FormFieldFacade.BorderWidthThin;
            editor.Facade.BorderStyle = FormFieldFacade.BorderStyleSolid;
            editor.Facade.Alignment = FormFieldFacade.AlignCenter;

            // Apply the appearance to the newly added field
            editor.DecorateField("ResetForm");

            // Attach JavaScript that resets the whole form when the button is pressed
            editor.SetFieldScript("ResetForm", "this.resetForm();");

            // Save the modified document
            editor.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
