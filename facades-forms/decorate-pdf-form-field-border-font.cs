// Decorate PDF Form Field with Border and Font Size
//
// Shows how to bind a PDF, set a blue border and a 12‑point font for a specific form field, and
// save the modified document using Aspose.Pdf.Facades.FormEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "source.pdf";
        const string outputPath = "output073.pdf";
        const string fieldName = "CustomerName";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // FormEditor implements IDisposable, so wrap it in a using block.
        using (FormEditor editor = new FormEditor())
        {
            // Bind the source PDF document.
            editor.BindPdf(inputPath);

            // Configure the appearance facade – colors are System.Drawing.Color.
            editor.Facade.BorderColor = System.Drawing.Color.Blue; // blue border (fully qualified)
            editor.Facade.FontSize = 12F;                           // font size 12

            // Apply the facade settings to the specific field.
            editor.DecorateField(fieldName);

            // Save the modified PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Decorated PDF saved to '{outputPath}'.");
    }
}
