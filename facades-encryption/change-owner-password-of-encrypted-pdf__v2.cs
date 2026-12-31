// Change Owner Password of Encrypted PDF
//
// Demonstrates loading an AES‑256 encrypted PDF with the existing user password, preserving its
// permissions, and re‑encrypting it with a new owner password while keeping the user password
// unchanged.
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
        const string outputPath = "owner_changed.pdf";
        const string userPassword = "user123";          // existing user password (unchanged)
        const string newOwnerPassword = "newOwner456"; // new owner password

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the encrypted PDF using the known user password
            Document pdfDoc = new Document(inputPath, userPassword);

            // Preserve the current permissions (cast from int to Permissions enum)
            Permissions currentPermissions = (Permissions)pdfDoc.Permissions;

            // Re‑encrypt with the same user password and the new owner password.
            // Keep the encryption algorithm as AES‑256 (most common and secure).
            pdfDoc.Encrypt(userPassword, newOwnerPassword, currentPermissions, CryptoAlgorithm.AESx256);

            // Save the updated PDF
            pdfDoc.Save(outputPath);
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
