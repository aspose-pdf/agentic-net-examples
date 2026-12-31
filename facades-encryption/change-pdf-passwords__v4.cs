// Change PDF Passwords Using Aspose.Pdf
//
// Demonstrates opening an encrypted PDF with the owner password, changing its user and owner
// passwords, and saving the re‑protected document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath   = "encrypted_input.pdf";
        const string outputPath  = "reprotected_output.pdf";
        const string oldOwnerPwd = "oldOwnerPassword";   // owner password of the source file
        const string newUserPwd  = "newUserPassword";    // password you want to set for users
        const string newOwnerPwd = "newOwnerPassword";   // password you want to set for the owner

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the encrypted PDF using the known owner password.
            // The Document constructor that accepts (string filePath, string password) works for both
            // user and owner passwords; providing the owner password gives full access.
            using (Document doc = new Document(inputPath, oldOwnerPwd))
            {
                // Change passwords. The overload requires three arguments – user, owner and permission passwords.
                // If you do not need a separate permission password, pass an empty string.
                doc.ChangePasswords(newUserPwd, newOwnerPwd, string.Empty);

                // Save the re‑protected PDF.
                doc.Save(outputPath);
            }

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
