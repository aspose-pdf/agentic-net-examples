// Map PDF Files to Their Password Types
//
// Shows how to bind each PDF with PdfFileInfo, read its PasswordType enum, and write a JSON file
// that maps file names to their password protection type.
//
// Aspose.PDF for .NET 26.11.0 example (Facades protection), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Directory containing the PDF files to process
        string inputDirectory = "pdfs";

        // Path for the generated JSON output
        string outputJsonPath = "passwordTypes.json";

        if (!Directory.Exists(inputDirectory))
        {
            Console.Error.WriteLine($"Input directory not found: {inputDirectory}");
            return;
        }

        // Mapping of file name -> password type (as string)
        var passwordMap = new Dictionary<string, string>();

        // Process each PDF file in the directory
        foreach (string pdfFilePath in Directory.GetFiles(inputDirectory, "*.pdf"))
        {
            string fileName = Path.GetFileName(pdfFilePath);

            // PdfFileInfo does not implement IDisposable, so a using block is not required
            PdfFileInfo fileInfo = new PdfFileInfo();

            // Bind the PDF file to the PdfFileInfo instance
            fileInfo.BindPdf(pdfFilePath);

            // Retrieve the password type (enum) and store its name
            var pwdType = fileInfo.PasswordType;
            passwordMap[fileName] = pwdType.ToString();
        }

        // Serialize the dictionary to formatted JSON
        JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string jsonContent = JsonSerializer.Serialize(passwordMap, jsonOptions);

        // Write the JSON content to the output file
        File.WriteAllText(outputJsonPath, jsonContent);

        Console.WriteLine($"Password type mapping saved to '{outputJsonPath}'.");
    }
}