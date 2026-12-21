// Change passwords of PDF encrypted with Document.Encrypt by opening with owner password, calling
// Document.ChangePasswords, then save.
//
// Aspose.PDF for .NET 26.12.0 example (Encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Paths
        const string inputPath  = "encrypted_input.pdf";
        const string outputPath = "reencrypted_output.pdf";

        // Existing owner password (used to open the document)
        const string currentOwnerPassword = "oldOwnerPass";

        // New passwords to set
        const string newUserPassword  = "newUserPass";
        const string newOwnerPassword = "newOwnerPass";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Open the encrypted PDF with the owner password
            using (Document doc = new Document(inputPath, currentOwnerPassword))
            {
                // Change the user and owner passwords.
                // The third argument is the new permission (owner) password; passing the same owner password is sufficient.
                doc.ChangePasswords(newUserPassword, newOwnerPassword, newOwnerPassword);

                // Save the PDF with the new passwords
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
