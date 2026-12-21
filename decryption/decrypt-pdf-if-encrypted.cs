// Load encrypted PDF, verify IsEncrypted, if true decrypt with Document.Decrypt(), otherwise copy
// file, then save.
//
// Aspose.PDF for .NET 26.12.0 example (Decryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string password   = "userPassword"; // password for encrypted PDFs

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF. If it is encrypted, the password is required.
        using (Document doc = new Document(inputPath, password))
        {
            // Check whether the document is encrypted.
            if (doc.IsEncrypted)
            {
                // Decrypt the document. Decrypt() takes no parameters.
                doc.Decrypt();
                Console.WriteLine("Document was encrypted and has been decrypted.");
            }
            else
            {
                Console.WriteLine("Document is not encrypted; copying as‑is.");
            }

            // Save the (decrypted or unchanged) document to the output path.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved file to '{outputPath}'.");
    }
}