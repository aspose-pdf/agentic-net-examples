// Change PDF Owner and User Passwords
//
// Demonstrates opening an encrypted PDF with the existing owner password, assigning new user and
// owner passwords, and saving the document with the updated encryption settings.
//
// Aspose.PDF for .NET 26.12.0 example (Encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "encrypted.pdf";
        const string outputPath = "passwordChanged.pdf";
        const string oldOwnerPassword = "owner2";
        const string newUserPassword = "newUser";
        const string newOwnerPassword = "newOwner";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Open the encrypted PDF using the existing owner password.
            using (Document doc = new Document(inputPath, oldOwnerPassword))
            {
                // Example permissions: allow printing and content extraction.
                Permissions perms = Permissions.PrintDocument | Permissions.ExtractContent;

                // Re‑encrypt with new user and owner passwords.
                doc.Encrypt(newUserPassword, newOwnerPassword, perms, CryptoAlgorithm.AESx256);

                // Save the PDF with the new passwords.
                doc.Save(outputPath);
            }

            Console.WriteLine($"Password changed and saved to '{outputPath}'.");
        }
        catch (InvalidPasswordException ex)
        {
            Console.Error.WriteLine($"Invalid password: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}