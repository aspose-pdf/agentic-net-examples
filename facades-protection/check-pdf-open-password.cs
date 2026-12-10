// Check if PDF Has an Open Password
//
// Demonstrates how to bind a PDF to PdfFileInfo, evaluate its HasOpenPassword property, and write
// the result to a JSON file.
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
        const string inputPdf = "input.pdf";
        const string outputJson = "open_password_status.json";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        try
        {
            // Bind the PDF file to PdfFileInfo to access its properties
            PdfFileInfo pdfInfo = new PdfFileInfo();
            pdfInfo.BindPdf(inputPdf);

            // Evaluate whether the PDF has an open password
            bool hasOpenPassword = pdfInfo.HasOpenPassword;

            // Prepare JSON payload
            var result = new { HasOpenPassword = hasOpenPassword };
            string json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });

            // Write the result to a JSON file
            File.WriteAllText(outputJson, json);

            Console.WriteLine($"Open password status written to '{outputJson}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}