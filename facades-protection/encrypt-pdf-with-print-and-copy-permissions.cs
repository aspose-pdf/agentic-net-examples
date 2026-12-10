// Encrypt PDF with Print and Copy Permissions
//
// Demonstrates loading a PDF, configuring permissions to allow printing and content extraction,
// applying AES‑256 encryption, and saving the protected document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades protection), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "protected.pdf";
        const string userPassword  = "user";   // password required to open the PDF
        const string ownerPassword = "owner";  // owner password for full rights

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Configure permissions: allow printing and copying (extract content)
            Permissions perms = Permissions.PrintDocument | Permissions.ExtractContent;

            // Apply encryption with AES‑256 algorithm
            doc.Encrypt(userPassword, ownerPassword, perms, CryptoAlgorithm.AESx256);

            // Save the protected PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Protected PDF saved to '{outputPath}'.");
    }
}