// Add Push Button with JavaScript Alert to PDF using FormEditor
//
// Demonstrates how to bind an existing PDF, add a push‑button field on the first page, attach a
// JavaScript alert to it, and save the modified document.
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
        const string sourcePath = "source.pdf";
        const string outputPath = "output025.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // FormEditor implements IDisposable, so wrap it in a using block.
        using (FormEditor editor = new FormEditor())
        {
            // Bind the existing PDF document.
            editor.BindPdf(sourcePath);

            // Add a push button named "AlertBtn" on page 1.
            // Parameters: FieldType, name, pageNumber (1‑based), llx, lly, urx, ury.
            editor.AddField(FieldType.PushButton, "AlertBtn", 1, 100f, 100f, 200f, 130f);

            // Attach JavaScript that shows an alert when the button is pressed.
            editor.SetFieldScript("AlertBtn", "app.alert('Hello');");

            // Save the modified PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"PDF with push button saved to '{outputPath}'.");
    }
}
