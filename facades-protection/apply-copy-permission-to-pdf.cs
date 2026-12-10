// Apply Copy Permission to PDF Using Aspose.Pdf
//
// Demonstrates loading a PDF, restricting all permissions except copy (extract content) using
// Aspose.Pdf's encryption API, and saving the secured document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades protection), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "secured.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document doc = new Document(inputPath);

        // Create a permission set that forbids everything (no flags) and then enable copy permission.
        // In Aspose.Pdf the Permissions enum is a flag enum – specifying only the flags you want
        // results in all other permissions being denied.
        Permissions permissions = Permissions.ExtractContent; // allows copying text/images

        // Apply the permissions using AES‑256 encryption. Empty strings are used for user/owner passwords
        // because the task does not require password protection – only privilege restriction.
        doc.Encrypt("", "", permissions, CryptoAlgorithm.AESx256);

        // Save the secured PDF
        doc.Save(outputPath);

        Console.WriteLine($"Secured PDF saved to '{outputPath}'.");
    }
}
