// Re‑encrypt PDF with 128‑bit RC4 while preserving passwords
//
// The example loads an existing password‑protected PDF, re‑applies encryption using 128‑bit RC4
// with the same user and owner passwords, sets specific permissions, and saves the newly encrypted
// file.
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
        const string outputPath = "re_encrypted_output.pdf";
        const string userPassword = "user123";
        const string ownerPassword = "owner123";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the encrypted PDF using the user password
        Document pdfDoc = new Document(inputPath, userPassword);

        // Define the permissions you want to keep (use only flags that exist in the current Aspose.Pdf version)
        Permissions perms = Permissions.PrintDocument |
                             Permissions.ModifyContent |
                             Permissions.ExtractContent;

        // Re‑encrypt the document with 128‑bit RC4 while preserving the same passwords
        pdfDoc.Encrypt(userPassword, ownerPassword, perms, CryptoAlgorithm.RC4x128);

        // Save the re‑encrypted PDF
        pdfDoc.Save(outputPath);

        Console.WriteLine($"Re‑encrypted PDF saved to '{outputPath}'.");
    }
}
