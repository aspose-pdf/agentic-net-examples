// Encrypt PDF with Owner Password and No Permissions
//
// Demonstrates loading a PDF, applying encryption with an owner password while forbidding all
// permissions, and saving the encrypted document.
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
        const string ownerPassword = "owner123";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the source PDF document
            Document doc = new Document(inputPath);

            // No user password, set the owner password and forbid all permissions
            Permissions noPermissions = (Permissions)0; // equivalent to "no permissions"
            doc.Encrypt(string.Empty, ownerPassword, noPermissions, CryptoAlgorithm.AESx128);

            // Save the encrypted PDF
            doc.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
