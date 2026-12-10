// Add Page and Text to Encrypted PDF
//
// Demonstrates opening an encrypted PDF with a password, adding a new blank page, inserting a text
// fragment, and saving the modified document.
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
        const string inputPath = "EncryptedD.pdf";
        const string outputPath = "SecureAdded.pdf";
        const string password = "key";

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
                // Add a new blank page at the end of the document
                Page newPage = doc.Pages.Add();

                // Create a text fragment with the desired content
                TextFragment tf = new TextFragment("Secure Content");
                // Position the text on the page (optional)
                tf.Position = new Position(100, 700);

                // Add the text fragment to the new page
                newPage.Paragraphs.Add(tf);

                // Save the updated PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Modified PDF saved as '{outputPath}'.");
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