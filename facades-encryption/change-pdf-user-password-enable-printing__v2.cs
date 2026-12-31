// Change PDF User Password and Enable Printing
//
// Demonstrates loading an encrypted PDF, updating the user password, setting the Print permission,
// and saving the document.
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
        const string oldUserPassword = "oldPass";
        const string newUserPassword = "newPass";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the encrypted PDF using the current user password
            Document pdfDoc = new Document(inputPath, oldUserPassword);

            // Define the permissions you want to allow – in this case printing only
            Permissions perms = Permissions.PrintDocument;

            // Re‑encrypt the document with the new user password and the required permissions
            // Owner password is set to null (empty) – you can provide a strong owner password if needed
            pdfDoc.Encrypt(newUserPassword, null, perms, CryptoAlgorithm.AESx128);

            // Save the updated PDF
            pdfDoc.Save(outputPath);

            Console.WriteLine($"PDF saved with new password and printing allowed: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
