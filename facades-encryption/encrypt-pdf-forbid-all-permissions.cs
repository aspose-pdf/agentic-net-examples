// Encrypt PDF with User/Owner Passwords and Forbid All Permissions
//
// Demonstrates loading a PDF, applying AES‑128 encryption with user and owner passwords, and
// disabling all document operations using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "encrypted.pdf";
        const string userPassword = "user123";
        const string ownerPassword = "owner123";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document doc = new Document(inputPath);

        // Forbid all operations – use an empty Permissions mask (no flags)
        Permissions perms = 0; // equivalent to DocumentPrivilege.ForbidAll

        // Encrypt the document with the specified passwords and permissions
        doc.Encrypt(userPassword, ownerPassword, perms, CryptoAlgorithm.AESx128);

        // Save the encrypted PDF
        doc.Save(outputPath);

        Console.WriteLine($"Encrypted PDF saved to '{outputPath}'.");
    }
}
