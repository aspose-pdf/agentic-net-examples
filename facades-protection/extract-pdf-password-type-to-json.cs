// Extract PDF Password Type and Save as JSON Metadata
//
// Demonstrates how to bind a PDF with PdfFileInfo, read its PasswordType enumeration, and write the
// information to a JSON metadata file.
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
        const string jsonPath = "metadata.json";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Bind the PDF file to PdfFileInfo to access file‑level properties
        PdfFileInfo fileInfo = new PdfFileInfo();
        fileInfo.BindPdf(pdfPath);

        // Retrieve the password type (None, User, Owner, Both)
        var passwordType = fileInfo.PasswordType; // Aspose.Pdf.Facades.PasswordType enum

        // Create an object to hold the metadata
        var metadata = new
        {
            FileName = Path.GetFileName(pdfPath),
            PasswordType = passwordType.ToString()
        };

        // Serialize the metadata to JSON with indentation
        string json = JsonSerializer.Serialize(metadata, new JsonSerializerOptions { WriteIndented = true });

        // Write the JSON to the output file
        File.WriteAllText(jsonPath, json);

        Console.WriteLine($"Metadata saved to '{jsonPath}'.");
    }
}