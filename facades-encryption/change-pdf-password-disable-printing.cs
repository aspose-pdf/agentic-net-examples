// Change PDF Passwords and Disable Printing with 256‑Bit AES
//
// Loads an encrypted PDF, re‑encrypts it with new user and owner passwords using 256‑bit AES, and
// disables printing by setting appropriate permissions.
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
        const string outputPath = "changed_password.pdf";
        const string currentUserPwd = "oldUserPassword";
        const string currentOwnerPwd = "oldOwnerPassword"; // not needed for loading, but kept for clarity
        const string newUserPwd = "newUserPassword";
        const string newOwnerPwd = "newOwnerPassword";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the encrypted PDF using the current user password.
        // The Document constructor accepts the user password; the owner password is not required for opening.
        Document doc = new Document(inputPath, currentUserPwd);

        // Define permissions that *do not* include printing.
        // Permissions enum replaces the old DocumentPrivilege class.
        Permissions perms = Permissions.ModifyContent |
                             Permissions.ExtractContent |
                             Permissions.ModifyTextAnnotations |
                             Permissions.FillForm |
                             Permissions.ExtractContentWithDisabilities |
                             Permissions.AssembleDocument |
                             Permissions.PrintingQuality; // PrintDocument flag is omitted => printing is forbidden.

        // Re‑encrypt the document with the new passwords, 256‑bit AES encryption.
        // CryptoAlgorithm.AESx256 corresponds to the former CryptoAlgorithm.AES.
        doc.Encrypt(newUserPwd, newOwnerPwd, perms, CryptoAlgorithm.AESx256);

        // Save the updated PDF.
        doc.Save(outputPath);
    }
}
