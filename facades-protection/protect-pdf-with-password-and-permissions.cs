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
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the source PDF document.
        Document doc = new Document(inputPath);

        // Define the permissions you want to allow: copy (ExtractContent) and print (PrintDocument).
        Permissions perms = Permissions.PrintDocument | Permissions.ExtractContent;

        // Apply password protection with the desired permissions.
        // Using AES‑256 encryption for strong security.
        doc.Encrypt(userPassword, ownerPassword, perms, CryptoAlgorithm.AESx256);

        // Save the protected PDF.
        doc.Save(outputPath);

        Console.WriteLine($"Protected PDF saved to '{outputPath}'.");
    }
}
