// Rename PDF Form Field Using FormEditor
//
// Demonstrates how to load a PDF, rename a form field, and save the updated document using
// Aspose.Pdf's FormEditor facade.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "source.pdf";
        const string outputPath = "renamed1.pdf";

        // Verify that the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // FormEditor is a Facades class used for manipulating form fields
            using (FormEditor formEditor = new FormEditor())
            {
                // Load the PDF into the editor
                formEditor.BindPdf(inputPath);

                // Rename the field "FirstName" to "GivenName"
                formEditor.RenameField("FirstName", "GivenName");

                // Save the modified PDF
                formEditor.Save(outputPath);
            }

            Console.WriteLine($"Field renamed and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}