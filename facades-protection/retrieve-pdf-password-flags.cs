// Retrieve PDF Open and Edit Password Flags
//
// The example loads a PDF, binds it to a PdfFileInfo object, and checks whether the document has an
// open password and an edit (owner) password. The results are saved as a formatted JSON file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades protection), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using System.Text.Json;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string jsonPath = "passwordInfo.json";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Bind the PDF file to PdfFileInfo to access security properties
        PdfFileInfo pdfInfo = new PdfFileInfo();
        pdfInfo.BindPdf(pdfPath);

        bool hasOpenPassword = pdfInfo.HasOpenPassword;
        bool hasEditPassword = pdfInfo.HasEditPassword;

        // Create an anonymous object to hold the results
        var result = new
        {
            HasOpenPassword = hasOpenPassword,
            HasEditPassword = hasEditPassword
        };

        // Serialize the object to JSON with indentation
        string json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });

        // Write JSON to a file
        File.WriteAllText(jsonPath, json);
        Console.WriteLine($"Password information saved to '{jsonPath}'.");
    }
}