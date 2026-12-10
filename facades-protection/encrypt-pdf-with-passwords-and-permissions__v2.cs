// Encrypt PDF with User and Owner Passwords and Set Permissions
//
// Demonstrates loading a PDF, applying user and owner passwords, configuring copy and print
// permissions, and saving the secured document using Aspose.Pdf.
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
        const string userPassword = "user123";
        const string ownerPassword = "owner123";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document doc = new Document(inputPath);

        // Define the permissions you want to allow (copy and print)
        Permissions perms = Permissions.ExtractContent | Permissions.PrintDocument;

        // Encrypt the document with user and owner passwords and the defined permissions.
        // AES‑256 is used here, but any supported CryptoAlgorithm can be chosen.
        doc.Encrypt(userPassword, ownerPassword, perms, CryptoAlgorithm.AESx256);

        // Save the protected PDF
        doc.Save(outputPath);

        Console.WriteLine($"Secured PDF saved to '{outputPath}'.");
    }
}
