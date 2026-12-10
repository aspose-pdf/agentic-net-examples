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
        const string inputPath  = "EncryptedI.pdf";
        const string outputPath = "EncryptedIAdded.pdf";
        const string password   = "abc123";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Open the encrypted PDF using the user password.
        using (Document doc = new Document(inputPath, password))
        {
            // Add a new blank page at the end of the document.
            Page newPage = doc.Pages.Add();

            // Create a text fragment with the desired content.
            TextFragment fragment = new TextFragment("Confidential");

            // Optionally set position, font size, etc.
            // fragment.Position = new Position(100, 700);
            // fragment.TextState.FontSize = 24;

            // Add the text fragment to the page.
            newPage.Paragraphs.Add(fragment);

            // Save the modified document.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved as '{outputPath}'.");
    }
}