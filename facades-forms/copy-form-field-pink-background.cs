// Copy DiscountCode Field to Page 2 with Pink Background
//
// Shows how to bind a PDF, copy an existing form field definition to another page, apply a pink
// background to the new field, and save the modified document using FormEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // needed for System.Drawing.Color
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "source.pdf";
        const string outputPath = "output113.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the source PDF to a FormEditor instance.
        using (FormEditor editor = new FormEditor())
        {
            editor.BindPdf(inputPath);

            // ------------------------------------------------------------
            // 1. Determine the field type of the existing "DiscountCode".
            // ------------------------------------------------------------
            using (Form formFacade = new Form())
            {
                formFacade.BindPdf(inputPath);
                FieldType discountFieldType = formFacade.GetFieldType("DiscountCode");

                // ------------------------------------------------------------
                // 2. Add a new field on page 2 using the same definition.
                //    The rectangle is defined by lower‑left (210,210) and an
                //    arbitrary size (e.g., 100×50). Adjust as needed.
                // ------------------------------------------------------------
                float llx = 210f;
                float lly = 210f;
                float urx = 310f; // llx + 100
                float ury = 260f; // lly + 50
                string newFieldName = "DiscountCodeCopy";
                editor.AddField(discountFieldType, newFieldName, 2, llx, lly, urx, ury);

                // ------------------------------------------------------------
                // 3. Decorate the newly added field – set a pink background.
                //    Decoration is performed via the editor's Facade. The
                //    Facade must be configured *before* calling DecorateField.
                // ------------------------------------------------------------
                editor.Facade = new FormFieldFacade
                {
                    // Fully qualify the colour to avoid the System.Drawing vs Aspose.Pdf ambiguity.
                    BackgroundColor = System.Drawing.Color.Pink
                };
                editor.DecorateField(newFieldName);
            }

            // Save the modified PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF to '{outputPath}'.");
    }
}
