// Encrypt PDF with AES‑256 and Allow Screen Readers
//
// Loads a PDF, enables the screen‑reader permission, encrypts it with AES‑256 using user and owner
// passwords, and saves the encrypted document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "encrypted.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document.
        Document doc = new Document(inputPath);

        // Define permissions – enable screen readers (AllowScreenReaders).
        // In Aspose.Pdf this is represented by Permissions.ExtractContentWithDisabilities.
        Permissions permissions = Permissions.ExtractContentWithDisabilities;

        // Encrypt using AES‑256 algorithm with user and owner passwords.
        // Note: the correct parameter name is 'cryptoAlgorithm', not 'algorithm'.
        doc.Encrypt(
            userPassword: "userPassword",
            ownerPassword: "ownerPassword",
            permissions: permissions,
            cryptoAlgorithm: CryptoAlgorithm.AESx256);

        // Save the encrypted PDF.
        doc.Save(outputPath);

        Console.WriteLine($"Encrypted PDF saved to '{outputPath}'.");
    }
}
