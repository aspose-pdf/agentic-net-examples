// Add Text Field with Appearance Flag to PDF
//
// Demonstrates how to open an existing PDF, add a text form field named "Notes", set an appearance
// flag using AnnotationFlags, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "draft_form_v5.pdf";
        const string outputPath = "notes_flag.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // FormEditor implements IDisposable, so wrap it in a using block.
        using (FormEditor editor = new FormEditor())
        {
            // Load the existing PDF.
            editor.BindPdf(inputPath);

            // Add a new text field named "Notes".
            // Parameters: field type, field name, page number (1‑based), lower‑left X/Y, upper‑right X/Y.
            editor.AddField(FieldType.Text, "Notes", 1, 100, 500, 300, 520);

            // Set an appearance‑related flag for the field.
            // The API provides SetFieldAppearance(string fieldName, AnnotationFlags flags).
            // "Print" is a common appearance flag; combine with others if needed.
            editor.SetFieldAppearance("Notes", AnnotationFlags.Print);

            // Save the modified PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"PDF with appearance flag saved to '{outputPath}'.");
    }
}
