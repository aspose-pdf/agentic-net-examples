// Encrypt PDF with Password and Allow Printing
//
// Demonstrates loading a PDF, applying user and owner passwords, enabling only printing permission,
// and saving the secured document.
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
        const string outputPath = "result.pdf";
        const string userPassword = "user123";
        const string ownerPassword = "owner123";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document.
        Document doc = new Document(inputPath);

        // Define the permissions you want to allow (printing in this case).
        Permissions perms = Permissions.PrintDocument;

        // Encrypt the document with the user/owner passwords and the desired permissions.
        // AES‑256 is used for strong encryption.
        doc.Encrypt(userPassword, ownerPassword, perms, CryptoAlgorithm.AESx256);

        // Save the secured PDF.
        doc.Save(outputPath);

        Console.WriteLine($"Secured PDF saved to '{outputPath}'.");
    }
}
