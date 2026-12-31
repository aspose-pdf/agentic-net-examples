// Copy and Style a PDF Form Field with FormEditor
//
// Shows how to bind an existing PDF, copy a form field definition to a specific page and
// coordinates, apply a purple border, and save the modified document using Aspose.Pdf FormEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.Drawing;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePdf = "source.pdf";
        const string outputPdf = "output112.pdf";
        const string fieldName = "Quantity";

        // Verify source exists
        if (!System.IO.File.Exists(sourcePdf))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePdf}");
            return;
        }

        // FormEditor implements IDisposable – use a using block
        using (FormEditor editor = new FormEditor())
        {
            // Bind the existing PDF document
            editor.BindPdf(sourcePdf);

            // Copy the field definition (without value) to page 1 at (200,200)
            // The overload requires a page name (string) before the page number.
            editor.CopyOuterField(fieldName, null, 1, 200f, 200f);

            // Decorate the copied field's border with a purple colour.
            // Fully qualify the colour to avoid ambiguity between System.Drawing.Color and Aspose.Pdf.Color.
            editor.Facade.BorderColor = System.Drawing.Color.Purple;
            editor.DecorateField(fieldName);

            // Save the modified PDF
            editor.Save(outputPdf);
        }

        Console.WriteLine($"Field '{fieldName}' copied and styled. Output saved to '{outputPdf}'.");
    }
}
