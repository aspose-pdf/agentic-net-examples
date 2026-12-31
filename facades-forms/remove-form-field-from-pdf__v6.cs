// Remove a Form Field from a PDF using FormEditor
//
// Shows how to load a PDF, delete a specific form field, and save the updated document using
// Aspose.Pdf's FormEditor class.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "source.pdf";
        const string outputPath = "removed1.pdf";
        const string fieldName = "FirstName";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // FormEditor implements IDisposable (Close is called automatically).
        using (var editor = new FormEditor())
        {
            try
            {
                // Load the PDF.
                editor.BindPdf(inputPath);

                // Remove the specified form field.
                editor.RemoveField(fieldName);

                // Save the modified PDF.
                editor.Save(outputPath);

                Console.WriteLine($"Field '{fieldName}' removed. Saved to '{outputPath}'.");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
