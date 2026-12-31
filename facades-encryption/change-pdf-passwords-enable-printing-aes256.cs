// Change PDF Passwords with 256‑bit AES Encryption
//
// Loads an encrypted PDF, binds it to PdfFileSecurity, updates both user and owner passwords,
// enables printing, applies 256‑bit AES encryption, and saves the modified file.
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
        const string inputPath = "encrypted_input.pdf";
        const string outputPath = "changed_password.pdf";
        const string oldUserPassword = "oldUserPass"; // not needed for BindPdf, kept for reference
        const string oldOwnerPassword = "oldOwnerPass";
        const string newUserPassword = "newUserPass123";
        const string newOwnerPassword = "newOwnerPass123";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the encrypted PDF (BindPdf accepts only a path or a Stream)
        var security = new PdfFileSecurity();
        security.BindPdf(inputPath);

        // Create a privilege set: start from ForbidAll and enable printing
        DocumentPrivilege privilege = DocumentPrivilege.ForbidAll;
        privilege.AllowPrint = true;

        // Change both passwords, apply the privilege, use 256‑bit key size and AES algorithm
        bool changed = security.ChangePassword(
            oldOwnerPassword,   // current owner password (first argument)
            newUserPassword,
            newOwnerPassword,
            privilege,
            KeySize.x256,
            Algorithm.AES);

        if (!changed)
        {
            Console.Error.WriteLine("Password change failed.");
            return;
        }

        // Save the updated PDF to a new file
        security.Save(outputPath);
        Console.WriteLine($"Passwords updated and saved to '{outputPath}'.");
    }
}
