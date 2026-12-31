// Change Owner Password and Enable Printing for Encrypted PDF
//
// Demonstrates loading an encrypted PDF with a user password, updating the owner password, granting
// print permission, and saving the re‑encrypted document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "encrypted.pdf";
        const string outputPath = "updated.pdf";
        const string userPassword = "user123";
        const string newOwnerPassword = "newOwner456";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the encrypted PDF using the existing user password
        Document pdfDoc = new Document(inputPath, userPassword);

        // Set permissions to allow printing
        Permissions perms = Permissions.PrintDocument;

        // Re‑encrypt the document with the same user password, a new owner password, and the desired permissions
        pdfDoc.Encrypt(userPassword, newOwnerPassword, perms, CryptoAlgorithm.AESx256);

        // Save the updated PDF
        pdfDoc.Save(outputPath);

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}
