// Update PDF Passwords Using PdfFileSecurity
//
// Shows how to bind to an encrypted PDF, decrypt it with the owner password, set new user and owner
// passwords while keeping the default RC4 128‑bit encryption, and save the updated file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "encrypted_input.pdf";
        const string outputPath = "encrypted_output.pdf";
        const string oldUserPwd  = "oldUserPassword";
        const string oldOwnerPwd = "oldOwnerPassword";
        const string newUserPwd  = "newUserPassword";
        const string newOwnerPwd = "newOwnerPassword";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the encrypted PDF (single‑argument overload).
        var security = new PdfFileSecurity();
        security.BindPdf(inputPath);

        // Decrypt the document using the owner password (single‑argument overload).
        security.DecryptFile(oldOwnerPwd);

        // Re‑encrypt the document with the new passwords.
        // Keep the default encryption algorithm (RC4) and key size (128‑bit).
        security.EncryptFile(
            newUserPwd,
            newOwnerPwd,
            DocumentPrivilege.AllowAll, // grant all permissions
            KeySize.x128,
            Algorithm.RC4);

        // Save the updated PDF.
        security.Save(outputPath);

        Console.WriteLine($"Passwords updated and saved to '{outputPath}'.");
    }
}
