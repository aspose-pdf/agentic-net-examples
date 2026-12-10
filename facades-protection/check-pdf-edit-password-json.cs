// Check PDF for Edit Password and Write JSON Status
//
// Loads a PDF, binds it to PdfFileInfo to inspect security, determines if an edit (owner) password
// is set, and writes the boolean result to a JSON file.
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
        const string jsonPath = "status.json";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Bind the PDF to PdfFileInfo to inspect security attributes
        PdfFileInfo pdfInfo = new PdfFileInfo();
        pdfInfo.BindPdf(pdfPath);

        // Check if the document has an edit (owner) password
        bool hasEditPassword = pdfInfo.HasEditPassword;

        // Prepare data for JSON output
        var status = new { HasEditPassword = hasEditPassword };

        // Serialize to JSON (indented for readability)
        string json = JsonSerializer.Serialize(status, new JsonSerializerOptions { WriteIndented = true });

        // Write the JSON status to a file
        File.WriteAllText(jsonPath, json);

        Console.WriteLine($"Password status written to '{jsonPath}'.");
    }
}