// Re‑encrypt PDF with New Passwords and 256‑bit AES
//
// Loads an existing encrypted PDF, changes the user and owner passwords, enables printing, and
// saves the document using 256‑bit AES encryption.
//
// Aspose.PDF for .NET 26.12.0 example (Facades encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "encrypted_input.pdf";
        const string outputPath = "reprotected_output.pdf";
        const string currentPassword = "oldUserPass";   // password required to open the existing PDF
        const string newUserPassword = "newUserPass";
        const string newOwnerPassword = "newOwnerPass";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the existing encrypted PDF using the current password
            Document doc = new Document(inputPath, currentPassword);

            // Enable printing and apply 256‑bit AES encryption with new passwords
            Permissions perms = Permissions.PrintDocument; // enable printing
            doc.Encrypt(newUserPassword, newOwnerPassword, perms, CryptoAlgorithm.AESx256);

            // Save the re‑encrypted PDF
            doc.Save(outputPath);

            Console.WriteLine($"PDF re‑encrypted and saved to '{outputPath}'.");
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
