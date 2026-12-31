// Change Owner Password and Disable Printing in Encrypted PDF
//
// Demonstrates loading an encrypted PDF with a user password, setting a new owner password,
// restricting printing via permission flags, and saving the updated document.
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
        const string outputPath = "restricted_output.pdf";
        const string userPassword = "user123";          // existing user password
        const string newOwnerPassword = "newOwner456"; // the new owner password we want to set

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the encrypted PDF using the current user password
            Document pdfDoc = new Document(inputPath, userPassword);

            // Define the permissions we want to allow.
            // We omit Permissions.PrintDocument to forbid printing.
            Permissions allowedPermissions = Permissions.ModifyContent |
                                            Permissions.ExtractContent |
                                            Permissions.ModifyTextAnnotations |
                                            Permissions.FillForm |
                                            Permissions.AssembleDocument |
                                            Permissions.PrintingQuality; // optional high‑quality flag

            // Re‑encrypt the document with the same user password, a new owner password,
            // and the permissions mask that disables printing.
            pdfDoc.Encrypt(userPassword, newOwnerPassword, allowedPermissions, CryptoAlgorithm.AESx256);

            // Save the updated PDF
            pdfDoc.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
