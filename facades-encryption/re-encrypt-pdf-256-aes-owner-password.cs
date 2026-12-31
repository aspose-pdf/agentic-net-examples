// Change Owner Password and Re‑encrypt PDF with 256‑bit AES
//
// Demonstrates how to bind an encrypted PDF, change its owner password while keeping the user
// password, and re‑encrypt the document using 256‑bit AES encryption.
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
        const string outputPath = "reencrypted_output.pdf";
        const string userPassword = "user123";        // existing user password (will stay the same)
        const string currentOwnerPassword = "owner123"; // current owner password – for demo we assume we know it
        const string newOwnerPassword = "newOwner456"; // new owner password

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the encrypted PDF – BindPdf takes only the file path (no password).
        var security = new PdfFileSecurity();
        security.BindPdf(inputPath);

        // Change the owner password while keeping the same user password.
        // Overload: ChangePassword(string ownerPassword, string newUserPassword, string newOwnerPassword,
        //                           DocumentPrivilege privilege, KeySize keySize, Algorithm algorithm)
        bool changed = security.ChangePassword(
            currentOwnerPassword,   // current owner password
            userPassword,           // new (or same) user password
            newOwnerPassword,       // new owner password
            DocumentPrivilege.AllowAll, // preserve all permissions
            KeySize.x256,
            Algorithm.AES);

        if (!changed)
        {
            Console.Error.WriteLine("Failed to change the password or re‑encrypt the PDF.");
            return;
        }

        // Save the re‑encrypted PDF.
        security.Save(outputPath);
        Console.WriteLine($"Re‑encrypted PDF saved to '{outputPath}'.");
    }
}
