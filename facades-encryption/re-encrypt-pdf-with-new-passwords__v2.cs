// Re‑encrypt PDF with New Passwords and Enable Printing
//
// The example loads an encrypted PDF using the existing user password, changes the user and owner
// passwords, grants printing permission, and saves the re‑secured document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath        = "encrypted_input.pdf";
        const string outputPath       = "resecured_output.pdf";
        const string oldUserPassword  = "oldUser";
        const string oldOwnerPassword = "oldOwner"; // not used directly, kept for reference
        const string newUserPassword  = "newUser123";
        const string newOwnerPassword = "newOwner123";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the encrypted PDF using the current user password.
            Document pdfDoc = new Document(inputPath, oldUserPassword);

            // Define the permissions you want to allow – in this case, printing.
            Permissions permissions = Permissions.PrintDocument;

            // Re‑encrypt the document with the new user/owner passwords and the desired permissions.
            pdfDoc.Encrypt(newUserPassword, newOwnerPassword, permissions, CryptoAlgorithm.AESx256);

            // Save the updated PDF.
            pdfDoc.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
