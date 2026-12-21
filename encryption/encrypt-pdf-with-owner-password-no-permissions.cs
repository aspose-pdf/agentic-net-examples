// Encrypt PDF with Owner Password and Forbid All Permissions
//
// The example opens an existing PDF using its owner password, applies AES‑256 encryption with a
// user password, revokes all permissions, and saves the protected document.
//
// Aspose.PDF for .NET 26.12.0 example (Encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "encrypted.pdf";
        const string ownerPassword = "owner123";
        const string userPassword = "user123";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Open the PDF using the owner password
            using (Document doc = new Document(inputPath, ownerPassword))
            {
                // Encrypt with user password, owner password, forbid all privileges, using AES-256
                // "ForbidAll" translates to a permissions mask with no flags set (0).
                Permissions noPermissions = 0; // equivalent to DocumentPrivilege.ForbidAll
                doc.Encrypt(userPassword, ownerPassword, noPermissions, CryptoAlgorithm.AESx256);

                // Save the encrypted PDF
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
