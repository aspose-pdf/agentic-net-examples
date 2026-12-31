// Change Owner Password of Encrypted PDF While Preserving Permissions
//
// Loads an encrypted PDF using the existing user password, retrieves the current permissions,
// re‑encrypts the document with a new owner password while keeping the original permissions
// unchanged, and saves the result.
//
// Aspose.PDF for .NET 26.12.0 example (Facades encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath        = "encrypted_input.pdf";
        const string outputPath       = "owner_changed.pdf";
        const string userPassword     = "user123";
        const string newOwnerPassword = "newOwner456";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the encrypted PDF using the existing user password
            Document pdfDoc = new Document(inputPath, userPassword);

            // Preserve the current permissions (printing, etc.)
            Permissions currentPermissions = (Permissions)pdfDoc.Permissions;

            // Re‑encrypt the document with the same user password, a new owner password
            // and the original permissions so printing rights stay unchanged.
            pdfDoc.Encrypt(userPassword, newOwnerPassword, currentPermissions, CryptoAlgorithm.AESx128);

            // Save the updated PDF
            pdfDoc.Save(outputPath);

            Console.WriteLine($"Owner password updated and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
