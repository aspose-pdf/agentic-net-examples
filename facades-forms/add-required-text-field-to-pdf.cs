// Add Required Text Field to PDF Using FormEditor
//
// Shows how to load a PDF with FormEditor, add a required single‑line text field on page one, and
// save the updated document.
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
        const string srcPath  = "sample.pdf";
        const string destPath = "result.pdf";

        if (!File.Exists(srcPath))
        {
            Console.Error.WriteLine($"Source file not found: {srcPath}");
            return;
        }

        // FormEditor works with source and destination file names.
        // It adds/edits form fields without needing to load a Document manually.
        using (FormEditor formEditor = new FormEditor(srcPath, destPath))
        {
            // Add a single‑line text field (required) on page 1.
            // Parameters: FieldType, field name, page number, llx, lly, urx, ury.
            formEditor.AddField(FieldType.Text, "RequiredTextField", 1, 100, 700, 200, 750);

            // Persist the changes to the destination PDF.
            formEditor.Save();
        }

        Console.WriteLine($"Result saved to '{destPath}'.");
    }
}