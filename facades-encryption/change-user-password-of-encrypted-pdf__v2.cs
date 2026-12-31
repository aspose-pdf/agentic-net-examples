// Update User Password of Encrypted PDF
//
// Shows how to load an encrypted PDF, keep the existing owner password and permissions, change only
// the user password, and save the updated document.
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
        const string outputPath = "updated_user_password.pdf";
        const string currentUserPassword = "oldUserPassword";
        const string newUserPassword = "newUserPassword";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the encrypted PDF using the current user password.
            // The Document constructor that accepts a password will decrypt the file for us.
            var doc = new Document(inputPath, currentUserPassword);

            // Preserve the existing owner password and permissions.
            // Passing null for the owner password tells Aspose.PDF to keep the current owner password unchanged.
            // The Permissions mask can be obtained from the already‑opened document via the Permissions property.
            Permissions existingPermissions = (Permissions)doc.Permissions;

            // Re‑encrypt the document with the new user password while leaving the owner password untouched.
            doc.Encrypt(newUserPassword, null, existingPermissions, CryptoAlgorithm.AESx128);

            // Save the updated PDF.
            doc.Save(outputPath);

            Console.WriteLine($"User password updated and saved to '{outputPath}'.");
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
