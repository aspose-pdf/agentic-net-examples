// Open a PDF with owner password "owner2", decrypt it, then change passwords to
// "userChanged"/"ownerChanged", save as "changedAfterDecrypt.pdf".
//
// Aspose.PDF for .NET 26.12.0 example (Decryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "changedAfterDecrypt.pdf";
        const string ownerPassword = "owner2";
        const string newUserPassword = "userChanged";
        const string newOwnerPassword = "ownerChanged";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Open the encrypted PDF using the owner password (acts as the opening password)
            using (Document doc = new Document(inputPath, ownerPassword))
            {
                // Remove existing encryption
                doc.Decrypt();

                // Define permissions for the new encryption
                Permissions perms = Permissions.PrintDocument | Permissions.ExtractContent;

                // Apply new passwords with AES-256 encryption
                doc.Encrypt(newUserPassword, newOwnerPassword, perms, CryptoAlgorithm.AESx256);

                // Save the re‑encrypted PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF saved as '{outputPath}'.");
        }
        catch (InvalidPasswordException ex)
        {
            Console.Error.WriteLine($"Password error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}