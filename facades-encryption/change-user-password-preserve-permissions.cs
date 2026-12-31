// Update User Password of Encrypted PDF While Preserving Permissions
//
// Demonstrates loading an encrypted PDF with the owner password, retrieving its current
// permissions, re‑encrypting it with a new user password, and saving the document without altering
// existing permissions.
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
        const string outputPath = "encrypted_output.pdf";
        const string ownerPassword = "owner123";      // existing owner password
        const string newUserPassword = "newUser456"; // new user password to set

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the encrypted PDF using the known owner password.
        // The Document constructor that accepts (string path, string password) opens the file with the owner password.
        Document pdfDoc = new Document(inputPath, ownerPassword);

        // Retrieve the current permissions mask. The Permissions enum is a [Flags] enum, so we can cast the raw int.
        Permissions currentPermissions = (Permissions)pdfDoc.Permissions;

        // Re‑encrypt the document with the new user password while preserving the existing permissions.
        // Choose an algorithm (AES‑256 is recommended for modern PDFs).
        pdfDoc.Encrypt(newUserPassword, ownerPassword, currentPermissions, CryptoAlgorithm.AESx256);

        // Save the updated PDF.
        pdfDoc.Save(outputPath);

        Console.WriteLine($"User password updated and PDF saved to '{outputPath}'.");
    }
}
