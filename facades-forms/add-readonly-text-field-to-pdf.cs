// Add Read‑Only Text Field to PDF Form
//
// Shows how to load a PDF with FormEditor, add a text field named "Address", mark it as read‑only
// using PropertyFlag, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Annotations; // for PropertyFlag enum

class Program
{
    static void Main()
    {
        const string inputPath = "draft_form.pdf";
        const string outputPath = "readonly_address.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF into FormEditor
        using (FormEditor editor = new FormEditor())
        {
            editor.BindPdf(inputPath);

            // Add a text field named "Address" on page 1
            // Parameters: FieldType, name, pageNumber, llx, lly, urx, ury
            editor.AddField(FieldType.Text, "Address", 1, 100f, 500f, 300f, 520f);

            // Mark the field as read‑only
            editor.SetFieldAttribute("Address", PropertyFlag.ReadOnly);

            // Save the updated PDF
            editor.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF with read‑only address field to '{outputPath}'.");
    }
}
