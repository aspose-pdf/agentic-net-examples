// Change PDF User Password and Re‑encrypt with AES‑256
//
// Loads an encrypted PDF, changes its user password, and re‑applies 256‑bit AES encryption with
// specified permissions, then saves the updated file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath      = "encrypted_input.pdf";
        const string outputPath     = "reprotected_output.pdf";
        const string oldPassword    = "oldPassword";   // current user password
        const string newUserPassword = "newPassword"; // new user password
        const string ownerPassword  = "ownerPassword"; // owner password (can be null if not needed)

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the encrypted PDF using the existing password
            using (Document doc = new Document(inputPath, oldPassword))
            {
                // Define desired permissions (example: allow printing and content extraction)
                Permissions perms = Permissions.PrintDocument | Permissions.ExtractContent;

                // Re‑encrypt with AES 256‑bit algorithm and the new user password
                doc.Encrypt(newUserPassword, ownerPassword, perms, CryptoAlgorithm.AESx256);

                // Save the updated PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Password changed and PDF saved to '{outputPath}'.");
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