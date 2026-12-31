// Change User Password of an Encrypted PDF
//
// Shows how to verify that a PDF is encrypted, open it with the existing user password, replace the
// user password while keeping current permissions, and save the re‑protected document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades; // <-- added for PdfFileInfo

class Program
{
    static void Main()
    {
        const string inputPath = "encrypted_input.pdf";
        const string outputPath = "reprotected_output.pdf";
        const string oldUserPassword = "oldUserPass";
        const string newUserPassword = "newUserPass";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Verify that the PDF is encrypted
            PdfFileInfo fileInfo = new PdfFileInfo(inputPath);
            if (!fileInfo.IsEncrypted)
            {
                Console.WriteLine("The PDF is not encrypted. No password change needed.");
                return;
            }

            // Load the encrypted PDF using the current user password
            Document pdfDoc = new Document(inputPath, oldUserPassword);

            // Preserve the existing permissions (if any). PdfDocument.Permissions returns an int mask.
            Permissions currentPermissions = (Permissions)pdfDoc.Permissions;

            // Re‑encrypt the document with the new user password. Keep the owner password empty (or reuse the old one if known).
            // AES‑128 is used here; you can switch to AES‑256 or another algorithm if required.
            pdfDoc.Encrypt(newUserPassword, string.Empty, currentPermissions, CryptoAlgorithm.AESx128);

            // Save the updated PDF
            pdfDoc.Save(outputPath);

            Console.WriteLine($"User password changed and PDF saved to '{outputPath}'.");
        }
        catch (InvalidPasswordException ex)
        {
            Console.Error.WriteLine($"Invalid password: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
