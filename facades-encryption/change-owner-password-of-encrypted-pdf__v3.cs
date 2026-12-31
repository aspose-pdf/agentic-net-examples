// Re‑encrypt PDF with New Owner Password
//
// Loads an encrypted PDF, checks its encryption status, re‑encrypts it using the existing user
// password and a new owner password, and saves the updated file.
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
        const string inputPath      = "encrypted_input.pdf";
        const string outputPath     = "reprotected_output.pdf";
        const string currentUserPwd = "user123";   // existing user password
        const string newOwnerPwd    = "newOwner456"; // new owner password

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Verify that the file is encrypted
        PdfFileInfo fileInfo = new PdfFileInfo(inputPath);
        Console.WriteLine($"IsEncrypted: {fileInfo.IsEncrypted}");

        // Load the encrypted PDF using the existing user password
        using (Document pdfDoc = new Document(inputPath, currentUserPwd))
        {
            // Define permissions you want to keep (example: allow printing and content extraction)
            Permissions perms = Permissions.PrintDocument | Permissions.ExtractContent;

            // Re‑encrypt the document with the same user password and a new owner password
            // Use RC4x128 as a valid CryptoAlgorithm (AESx256 is also acceptable)
            pdfDoc.Encrypt(currentUserPwd, newOwnerPwd, perms, CryptoAlgorithm.RC4x128);

            // Save the updated PDF
            pdfDoc.Save(outputPath);
        }

        Console.WriteLine($"Re‑encrypted PDF saved to '{outputPath}'.");
    }
}