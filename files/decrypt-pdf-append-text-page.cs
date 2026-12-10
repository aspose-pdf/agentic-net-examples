// Decrypt PDF and Append a Text Page
//
// The example opens an encrypted PDF using a password, decrypts it, adds a new page containing the
// text "Decrypted Page", and saves the result as a new PDF file.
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
        const string inputPath = "EncryptedA.pdf";
        const string outputPath = "DecryptedA.pdf";
        const string password = "pwd123";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Open the encrypted PDF with the password
        using (Document doc = new Document(inputPath, password))
        {
            // Decrypt the document (no parameters required)
            doc.Decrypt();

            // Add a new page at the end of the document
            Page newPage = doc.Pages.Add();

            // Create a text fragment with the desired content
            TextFragment tf = new TextFragment("Decrypted Page");
            tf.TextState.FontSize = 12;
            tf.TextState.ForegroundColor = Aspose.Pdf.Color.Black;

            // Add the text fragment to the new page
            newPage.Paragraphs.Add(tf);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Decrypted PDF saved to '{outputPath}'.");
    }
}