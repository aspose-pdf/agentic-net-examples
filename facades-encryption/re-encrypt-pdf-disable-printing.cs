// Change PDF Passwords and Disable Printing
//
// The example loads an encrypted PDF with the existing user password, re‑encrypts it using new user
// and owner passwords while removing the print permission, and saves the updated file.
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
        const string outputPath       = "updated_security.pdf";
        const string oldUserPassword  = "oldUser";
        const string oldOwnerPassword = "oldOwner"; // not needed for opening, kept for reference
        const string newUserPassword  = "newUser123";
        const string newOwnerPassword = "newOwner123";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the encrypted PDF using the existing user password
            Document pdfDoc = new Document(inputPath, oldUserPassword);

            // Define the permissions you want to keep. Omit PrintDocument to disable printing.
            Permissions allowedPermissions = Permissions.ModifyContent |
                                             Permissions.ExtractContent |
                                             Permissions.ModifyTextAnnotations |
                                             Permissions.FillForm |
                                             Permissions.AssembleDocument;

            // Re‑encrypt the document with new passwords and the defined permissions.
            // AES‑256 is used here; you can switch to AESx128 or RC4 if required.
            pdfDoc.Encrypt(newUserPassword, newOwnerPassword, allowedPermissions, CryptoAlgorithm.AESx256);

            // Save the updated PDF
            pdfDoc.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
