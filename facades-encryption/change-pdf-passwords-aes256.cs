// Change PDF Password with 256‑bit AES Encryption
//
// Demonstrates loading an encrypted PDF, decrypting it with the existing user password, then
// re‑encrypting it with new user and owner passwords using a 256‑bit AES key, and saving the
// result.
//
// Aspose.PDF for .NET 26.12.0 example (Facades encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath        = "encrypted_input.pdf";
        const string outputPath       = "changed_password.pdf";
        const string oldUserPassword  = "oldUser";
        const string newUserPassword  = "newUser123";
        const string newOwnerPassword = "newOwner123";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind to the PDF (no password overload). The file is encrypted, so we must
        // decrypt it first using the existing user password.
        var security = new PdfFileSecurity();
        security.BindPdf(inputPath);
        security.DecryptFile(oldUserPassword);

        // Re‑encrypt the PDF with the new passwords, a 256‑bit key size and AES algorithm.
        // EncryptFile takes 5 arguments: user password, owner password, privilege set,
        // key size and algorithm.
        security.EncryptFile(
            newUserPassword,
            newOwnerPassword,
            DocumentPrivilege.ForbidAll, // keep the same restrictions as the original
            KeySize.x256,
            Algorithm.AES);

        // Save the newly encrypted PDF.
        security.Save(outputPath);

        Console.WriteLine($"Password changed and saved to '{outputPath}'.");
    }
}
