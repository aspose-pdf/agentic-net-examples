using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Security;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "protected.pdf";
        const string userPassword = "user123";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document doc = new Document(inputPath);

        // Define permissions: allow only printing
        Permissions permissions = Permissions.PrintDocument;

        // Encrypt the document with the user password and the defined permissions
        // Owner password is set to null (no owner password)
        // AES‑256 is used for strong encryption
        doc.Encrypt(userPassword, null, permissions, CryptoAlgorithm.AESx256);

        // Save the protected PDF
        doc.Save(outputPath);

        Console.WriteLine($"Protected PDF saved to '{outputPath}'.");
    }
}
