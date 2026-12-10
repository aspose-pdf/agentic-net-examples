// Delete a Form Field from PDF
//
// Shows how to load a PDF with Aspose.Pdf, remove the form field named "checkbox1", and save the
// updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Delete the form field named "checkbox1"
                doc.Form.Delete("checkbox1");

                // Save the updated PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Form field 'checkbox1' removed. Saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}