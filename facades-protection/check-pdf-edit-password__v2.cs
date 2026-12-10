// Check PDF for Edit (Owner) Password
//
// Shows how to bind a PDF with PdfFileInfo, evaluate the HasEditPassword property, and output the
// result to a JSON file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades protection), compile-tested before publishing.

using System;
using System.IO;
using System.Text.Json;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string jsonPath = "edit_password_status.json";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        try
        {
            // Bind the PDF file to PdfFileInfo to inspect security attributes
            PdfFileInfo fileInfo = new PdfFileInfo();
            fileInfo.BindPdf(pdfPath);

            // Evaluate whether the document has an edit (owner) password
            bool hasEditPassword = fileInfo.HasEditPassword;

            // Prepare JSON payload
            var result = new { HasEditPassword = hasEditPassword };
            string json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to the output file
            File.WriteAllText(jsonPath, json);

            Console.WriteLine($"Edit password status written to '{jsonPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing PDF: {ex.Message}");
        }
    }
}