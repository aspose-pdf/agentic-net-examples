// Encrypt PDF with User and Owner Passwords and Screen Reader Permission
//
// Demonstrates how to encrypt a PDF using AES‑128 with a user password, an owner password, and a
// permission that only allows screen readers, then saves the encrypted file.
//
// Aspose.PDF for .NET 26.11.0 example (Encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";      // source PDF
        const string outputPath = "alphaOmega.pdf"; // encrypted output

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Define the permission set: only allow screen readers (accessibility)
                Permissions perms = Permissions.ExtractContentWithDisabilities;

                // Encrypt with user password "alpha", owner password "omega",
                // AES 128‑bit algorithm, and the defined permissions
                doc.Encrypt("alpha", "omega", perms, CryptoAlgorithm.AESx128);

                // Save the encrypted document
                doc.Save(outputPath);
            }

            Console.WriteLine($"Encrypted PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
