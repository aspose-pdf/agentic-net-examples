// Apply Print and Copy Permissions to PDF
//
// Demonstrates loading a PDF, setting document privileges to allow printing and content extraction,
// encrypting with AES‑256, and saving the updated file.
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
        const string outputPath = "updated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document doc = new Document(inputPath);

        // Define the permissions: allow printing and copying (extract content)
        Permissions permissions = Permissions.PrintDocument | Permissions.ExtractContent;

        // Apply encryption with the defined permissions (no user/owner passwords, AES‑256 algorithm)
        doc.Encrypt("", "", permissions, CryptoAlgorithm.AESx256);

        // Save the updated PDF
        doc.Save(outputPath);

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}
