// Remove a Form Field from a PDF
//
// Demonstrates loading a PDF with Aspose.Pdf, checking for a specific form field, deleting it using
// the Form.Delete method, and saving the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string fieldName  = "termsCheckbox";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Ensure the form and the specific field exist before deletion
                if (doc.Form != null && doc.Form[fieldName] != null)
                {
                    doc.Form.Delete(fieldName);
                }

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Form field '{fieldName}' removed. Saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}