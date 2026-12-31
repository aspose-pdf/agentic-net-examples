// Change User Password of an Encrypted PDF
//
// Demonstrates how to verify that a PDF is encrypted, load it with the current user password,
// re‑encrypt it with a new user password, and save the updated document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;                 // Document, CryptoAlgorithm, InvalidPasswordException
using Aspose.Pdf.Facades;        // PdfFileInfo (used only for the IsEncrypted check)

class Program
{
    static void Main()
    {
        const string inputPath = "encrypted_input.pdf";
        const string outputPath = "reencrypted_output.pdf";
        const string oldUserPassword = "oldUserPass";
        const string newUserPassword = "newUserPass";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Verify that the PDF is encrypted using PdfFileInfo (available in the Facades namespace)
            PdfFileInfo info = new PdfFileInfo(inputPath);
            if (!info.IsEncrypted)
            {
                Console.WriteLine("The PDF is not encrypted. No password change needed.");
                return;
            }

            // Load the encrypted document with the current user password
            Document pdfDoc = new Document(inputPath, oldUserPassword);

            // Build a permission set that represents "all permissions".
            // Aspose.Pdf does not expose a Permissions.All member, so we combine all available flags.
            Permissions allPermissions = Permissions.PrintDocument |
                                          Permissions.ModifyContent |
                                          Permissions.ExtractContent |
                                          Permissions.ModifyTextAnnotations |
                                          Permissions.FillForm |
                                          Permissions.ExtractContentWithDisabilities |
                                          Permissions.AssembleDocument |
                                          Permissions.PrintingQuality;

            // Re‑encrypt the document with the new user password. Owner password is left unchanged (null).
            pdfDoc.Encrypt(newUserPassword, null, allPermissions, CryptoAlgorithm.AESx128);

            // Save the newly encrypted PDF
            pdfDoc.Save(outputPath);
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
