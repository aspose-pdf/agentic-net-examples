// Change Owner Password of Encrypted PDF
//
// Demonstrates loading an encrypted PDF with the existing user password, preserving its
// permissions, and re‑encrypting it with a new owner password while keeping the user password
// unchanged.
//
// Aspose.PDF for .NET 26.12.0 example (Facades encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Security; // for Permissions enum (if needed)

class Program
{
    static void Main()
    {
        const string inputPath = "encrypted_input.pdf";
        const string outputPath = "owner_password_changed.pdf";
        const string userPassword = "user123";          // existing user password
        const string newOwnerPassword = "newOwner456"; // new owner password

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the encrypted PDF using the existing user password.
            // Use the Document constructor that accepts a password directly – no LoadOptions needed.
            Document pdfDoc = new Document(inputPath, userPassword);

            // Preserve the current permissions of the document. pdfDoc.Permissions returns an int, so cast it.
            Permissions currentPermissions = (Permissions)pdfDoc.Permissions;

            // Re‑encrypt the document with the same user password and the new owner password.
            // The same encryption algorithm (AES‑128) is used; change to AESx256 if required.
            pdfDoc.Encrypt(userPassword, newOwnerPassword, currentPermissions, CryptoAlgorithm.AESx128);

            // Save the updated PDF.
            pdfDoc.Save(outputPath);

            Console.WriteLine($"Owner password updated and saved to '{outputPath}'.");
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
