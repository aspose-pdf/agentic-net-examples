// Add PhoneNumber Text Field to PDF Using FormEditor
//
// Shows how to bind an existing PDF, add a text form field named PhoneNumber on page 1, and save
// the modified document.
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
        const string inputPath = "source.pdf";
        const string outputPath = "output004.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Use FormEditor to manipulate form fields.
        using (FormEditor formEditor = new FormEditor())
        {
            // Bind the existing PDF document.
            formEditor.BindPdf(inputPath);

            // Add a text field named "PhoneNumber" on page 1.
            // AddField(FieldType, name, pageNumber, llx, lly, urx, ury)
            formEditor.AddField(FieldType.Text, "PhoneNumber", 1, 120, 180, 220, 200);

            // Save the modified PDF.
            formEditor.Save(outputPath);
        }

        Console.WriteLine($"Form field added and saved to '{outputPath}'.");
    }
}
