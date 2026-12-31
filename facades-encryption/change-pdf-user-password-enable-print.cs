// Change PDF User Password and Enable Printing Permission
//
// Loads an encrypted PDF, changes its user password, sets the printing permission, and saves the
// updated file.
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
        const string outputPath = "updated_output.pdf";
        const string oldUserPassword = "oldUserPassword";
        const string newUserPassword = "newUserPassword";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the encrypted PDF using the existing user password
        Document pdfDoc = new Document(inputPath, oldUserPassword);

        // Define the permissions you want to allow – in this case, printing
        Permissions allowedPermissions = Permissions.PrintDocument;

        // Re‑encrypt the document with the new user password and the desired permissions.
        // An empty owner password is used here; you can supply a custom one if needed.
        pdfDoc.Encrypt(newUserPassword, string.Empty, allowedPermissions, CryptoAlgorithm.AESx256);

        // Save the updated PDF
        pdfDoc.Save(outputPath);

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}
