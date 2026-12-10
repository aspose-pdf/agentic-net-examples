// Enable Copy Permission on PDF without Password
//
// Demonstrates loading a PDF, applying an encryption with no passwords, and enabling the AllowCopy
// (ExtractContent) permission, then saving the result.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document
            Document doc = new Document(inputPath);

            // Set permissions: allow content extraction (copy). No passwords are required.
            Permissions permissions = Permissions.ExtractContent; // AllowCopy equivalent
            doc.Encrypt(userPassword: "", ownerPassword: "", permissions, CryptoAlgorithm.AESx256);

            // Save the modified PDF
            doc.Save(outputPath);

            Console.WriteLine($"PDF saved with AllowCopy enabled to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
