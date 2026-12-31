// Encrypt PDF with User and Owner Passwords
//
// Shows how to load a PDF, apply AES‑256 encryption with user and owner passwords, grant full
// permissions, and save the encrypted document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Security;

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
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Define the permissions you want to grant (full access in this example)
            Permissions fullPermissions = Permissions.PrintDocument |
                                          Permissions.ModifyContent |
                                          Permissions.ExtractContent |
                                          Permissions.ModifyTextAnnotations |
                                          Permissions.FillForm |
                                          Permissions.AssembleDocument |
                                          Permissions.PrintingQuality;

            // Encrypt the document with the specified user/owner passwords and permissions.
            // AES‑256 is used here; you can switch to another algorithm if required.
            doc.Encrypt(userPassword, ownerPassword, fullPermissions, CryptoAlgorithm.AESx256);

            // Save the encrypted PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Encrypted PDF saved to '{outputPath}'.");
    }
}
