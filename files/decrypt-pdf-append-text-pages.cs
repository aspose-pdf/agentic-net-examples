// Decrypt PDF and Append Text Pages
//
// The example opens an encrypted PDF using a password, decrypts it, adds two new pages containing
// custom text, and saves the result as a new PDF file.
//
// Aspose.PDF for .NET 26.11.0 example (Files), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "EncryptedB.pdf";
        const string outputPath = "DecryptedB.pdf";
        const string password = "secret";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Open the encrypted PDF using the password
            using (Document doc = new Document(inputPath, password))
            {
                // Decrypt the document (no parameters required)
                doc.Decrypt();

                // Add first new page and insert text
                Page page1 = doc.Pages.Add();
                TextFragment tf1 = new TextFragment("First Decrypted");
                page1.Paragraphs.Add(tf1);

                // Add second new page and insert text
                Page page2 = doc.Pages.Add();
                TextFragment tf2 = new TextFragment("Second Decrypted");
                page2.Paragraphs.Add(tf2);

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Decrypted and modified PDF saved to '{outputPath}'.");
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