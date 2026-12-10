// Re‑encrypt PDF with 256‑bit AES and Change Password
//
// Loads an existing password‑protected PDF, updates the user and owner passwords, applies 256‑bit
// AES encryption with specified permissions, and saves the re‑encrypted document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath          = "encrypted_input.pdf";
        const string outputPath         = "reencrypted_output.pdf";
        const string currentUserPassword = "oldUserPassword";
        const string newUserPassword    = "newUserPassword";
        const string newOwnerPassword   = "newOwnerPassword";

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
                // Example permissions – adjust as needed
                Permissions perms = Permissions.PrintDocument | Permissions.ExtractContent;

                // Apply new 256‑bit AES encryption with the new passwords
                doc.Encrypt(newUserPassword, newOwnerPassword, perms, CryptoAlgorithm.AESx256);

                // Save the re‑encrypted PDF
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