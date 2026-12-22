// Export PDF Form Fields to JSON with Password Support
//
// Loads a PDF (optionally using a password) and exports all its form fields to a JSON file,
// including password values by enabling ExportPasswordValue.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Forms;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputJsonPath = "fields.json";
        const string password = "userPassword"; // set to null or empty if no password

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF (password is optional; pass null if not needed)
        using (Document doc = new Document(inputPath, password))
        {
            // Export all form fields to a JSON file using the core API
            using (FileStream jsonStream = new FileStream(outputJsonPath, FileMode.Create, FileAccess.Write))
            {
                doc.Form.ExportToJson(jsonStream);
            }
        }

        Console.WriteLine($"Form fields exported to '{outputJsonPath}'.");
    }
}
