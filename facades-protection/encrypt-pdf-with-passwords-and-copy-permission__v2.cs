// Encrypt PDF with Passwords and Allow Copy
//
// Shows how to load a PDF, apply AES‑256 encryption with user and owner passwords, enable content
// extraction (copy) permission, and save the secured document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades protection), compile-tested before publishing.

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
            Document doc = new Document(inputPath);

            // Set permissions: allow copying (extract content)
            Permissions permissions = Permissions.ExtractContent;

            // Encrypt the document with user and owner passwords, permissions and AES‑256 algorithm
            doc.Encrypt(userPassword, ownerPassword, permissions, CryptoAlgorithm.AESx256);

            // Save the secured PDF
            doc.Save(outputPath);

            Console.WriteLine($"Secured PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
