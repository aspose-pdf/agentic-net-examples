// Add Text and Encrypt PDF with Password
//
// The example loads a PDF, adds a "Confidential" text fragment to the first page, then encrypts the
// document with a user and owner password using AES‑256 and specific permissions before saving it.
//
// Aspose.PDF for .NET 26.11.0 example (Working with text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "encrypted.pdf";
        const string userPassword = "user123";
        const string ownerPassword = "owner123";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document
            using (Document doc = new Document(inputPath))
            {
                // Add a text fragment to the first page (1‑based indexing)
                Page page = doc.Pages[1];
                TextFragment tf = new TextFragment("Confidential");
                tf.Position = new Position(100, 700); // coordinates in points
                page.Paragraphs.Add(tf);

                // Set permissions for the encrypted document
                Permissions perms = Permissions.PrintDocument | Permissions.ExtractContent;

                // Encrypt using AES‑256 algorithm
                doc.Encrypt(userPassword, ownerPassword, perms, CryptoAlgorithm.AESx256);

                // Save the encrypted PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Encrypted PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}