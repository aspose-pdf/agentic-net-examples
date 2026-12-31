// Extract PDF Form Field Names to Text File
//
// Loads a PDF using Aspose.Pdf.Facades.Form, retrieves all AcroForm field names, and writes them to
// a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "fields.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        try
        {
            // Form class from Aspose.Pdf.Facades works with AcroForm fields
            using (Form form = new Form())
            {
                form.BindPdf(pdfPath);                     // Load the PDF
                string[] fieldNames = form.FieldNames;     // Retrieve all field names (property, not method)
                File.WriteAllLines(outputPath, fieldNames); // Save names to a text file
                Console.WriteLine($"Extracted {fieldNames.Length} field names to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
