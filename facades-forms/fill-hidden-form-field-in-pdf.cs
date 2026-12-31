// Fill Hidden PDF Form Field with Secret Data
//
// Shows how to load a PDF, locate a hidden form field by its name, assign a secret value to it, and
// save the modified document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "HiddenFilled.pdf";
        const string fieldName = "HiddenInfo";
        const string secretData = "MySecretValue";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document
            using (Document doc = new Document(inputPath))
            {
                // Locate the hidden field by its name (Name or FullName)
                var field = doc.Form?.Fields?.FirstOrDefault(f =>
                    string.Equals(f.Name, fieldName, StringComparison.Ordinal) ||
                    string.Equals(f.FullName, fieldName, StringComparison.Ordinal));

                if (field == null)
                {
                    Console.Error.WriteLine($"Field '{fieldName}' not found.");
                }
                else
                {
                    // Fill the field with the secret data
                    field.Value = secretData;
                }

                // Save the updated PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Hidden field '{fieldName}' filled and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
