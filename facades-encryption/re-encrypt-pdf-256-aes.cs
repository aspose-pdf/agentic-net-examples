// Re‑encrypt PDF with New Passwords Using 256‑bit AES
//
// Loads an existing encrypted PDF, changes the user and owner passwords, applies 256‑bit AES
// encryption, and saves the re‑encrypted document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;   // Document, Permissions, CryptoAlgorithm

class Program
{
    static void Main()
    {
        const string inputPath          = "encrypted_input.pdf";
        const string outputPath         = "reencrypted_output.pdf";
        const string currentUserPassword = "oldUserPwd";   // password that protects the source PDF
        const string newUserPassword    = "newUserPwd123"; // desired new user password
        const string newOwnerPassword   = "newOwnerPwd123"; // desired new owner password

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the encrypted PDF using the existing user password
            using (Document doc = new Document(inputPath, currentUserPassword))
            {
                // Define permissions for the re‑encrypted document (example: allow printing and content extraction)
                Permissions perms = Permissions.PrintDocument | Permissions.ExtractContent;

                // Re‑encrypt with new passwords using 256‑bit AES encryption
                doc.Encrypt(newUserPassword, newOwnerPassword, perms, CryptoAlgorithm.AESx256);

                // Save the newly encrypted PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Re‑encrypted PDF saved to '{outputPath}'.");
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