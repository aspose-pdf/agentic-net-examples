// Secure PDF for Form Filling Only
//
// Shows how to apply security settings to a PDF so that only form filling is permitted while
// editing, printing, and content extraction are blocked, using Aspose.Pdf encryption.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs ZUGFeRD operators), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "secured.pdf";
        const string userPassword = "user123";
        const string ownerPassword = "owner123";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document
            using (Document doc = new Document(inputPath))
            {
                // Allow only form filling; all other actions (editing, printing, content extraction) are denied
                Permissions perms = Permissions.FillForm;

                // Encrypt the document using AES‑256 algorithm
                doc.Encrypt(userPassword, ownerPassword, perms, CryptoAlgorithm.AESx256);

                // Save the secured PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF secured and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}