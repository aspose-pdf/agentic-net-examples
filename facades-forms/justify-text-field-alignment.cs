// Justify Text Field Alignment in PDF with FormEditor
//
// Loads a PDF, sets the alignment of the form field "Text2" to justified using FormEditor and
// FormFieldFacade, decorates the field, and saves the updated document.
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
        const string outputPath = "Aligned.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // FormEditor works directly with the PDF file; it does not implement IDisposable.
        FormEditor editor = new FormEditor();
        editor.BindPdf(inputPath);

        // Configure the appearance for the target field via the Facade.
        editor.Facade.Alignment = FormFieldFacade.AlignJustified; // alignment constant is an int
        editor.Facade.BorderColor = System.Drawing.Color.Black;   // fully‑qualified to avoid ambiguity
        editor.Facade.BorderWidth = 1f;                          // float width (1 point)

        // Apply the configured appearance to the specific field "Text2".
        editor.DecorateField("Text2");

        // Save the modified PDF.
        editor.Save(outputPath);

        Console.WriteLine($"Aligned PDF saved to '{outputPath}'.");
    }
}
