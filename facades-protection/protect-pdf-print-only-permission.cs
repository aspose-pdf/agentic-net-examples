// Protect PDF with Print‑Only Permission
//
// Demonstrates loading a PDF, applying AES‑256 encryption with user and owner passwords, and
// restricting permissions to allow only printing before saving the protected file.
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
        const string outputPath = "protected.pdf";
        const string userPassword = "user123";
        const string ownerPassword = "owner123";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document doc = new Document(inputPath);

        // Configure permissions – allow only printing
        Permissions permissions = Permissions.PrintDocument;

        // Encrypt the document with user and owner passwords (AES‑256)
        doc.Encrypt(userPassword, ownerPassword, permissions, CryptoAlgorithm.AESx256);

        // Save the protected PDF
        doc.Save(outputPath);

        Console.WriteLine($"Protected PDF saved to '{outputPath}'.");
    }
}
