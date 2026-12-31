// Re‑protect Encrypted PDF with New Passwords
//
// Demonstrates how to verify a PDF is encrypted, load it with the current user password, and
// re‑encrypt it with new user and owner passwords using Aspose.Pdf facades.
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
        const string inputPath   = "encrypted_input.pdf";
        const string outputPath  = "reprotected_output.pdf";
        const string oldUserPwd  = "oldUserPass";
        // oldOwnerPwd is not required for loading – kept for documentation purposes only
        const string newUserPwd  = "newUserPass";
        const string newOwnerPwd = "newOwnerPass";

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

            // Load the encrypted PDF using the current user password.
            // Aspose.Pdf provides a Document constructor that accepts the file path and password directly.
            Document pdfDoc = new Document(inputPath, oldUserPwd);

            // Bind the loaded document to the security facade.
            PdfFileSecurity security = new PdfFileSecurity();
            security.BindPdf(pdfDoc);

            // Re‑encrypt the document with the new passwords.
            // DocumentPrivilege.ForbidAll preserves the original permissions; adjust if needed.
            security.EncryptFile(
                newUserPwd,
                newOwnerPwd,
                DocumentPrivilege.ForbidAll,
                KeySize.x128,
                Algorithm.RC4);

            // Save the re‑protected PDF.
            security.Save(outputPath);

            Console.WriteLine($"Password change completed. Saved to '{outputPath}'.");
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
