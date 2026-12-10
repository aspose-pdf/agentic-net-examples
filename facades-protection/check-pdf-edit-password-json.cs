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