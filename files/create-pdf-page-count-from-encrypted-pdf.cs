// Create PDF Showing Page Count of an Encrypted PDF
//
// The example opens an encrypted PDF using a password, reads its page count, and generates a new
// PDF that displays this count.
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
        const string encryptedPath = "EncryptedH.pdf";
        const string password = "secret";
        const string outputPath = "EncryptedHCount.pdf";

        if (!File.Exists(encryptedPath))
        {
            Console.Error.WriteLine($"File not found: {encryptedPath}");
            return;
        }

        // Open the encrypted PDF with the password
        using (Document encryptedDoc = new Document(encryptedPath, password))
        {
            // Retrieve the page count
            int pageCount = encryptedDoc.Pages.Count;

            // Create a new PDF document
            using (Document newDoc = new Document())
            {
                // Add a page
                Page page = newDoc.Pages.Add();

                // Create a text fragment showing the page count
                TextFragment tf = new TextFragment($"Page count: {pageCount}");
                tf.TextState.FontSize = 14;
                tf.TextState.Font = FontRepository.FindFont("Arial");

                // Add the text fragment to the page
                page.Paragraphs.Add(tf);

                // Save the new PDF
                newDoc.Save(outputPath);
            }
        }

        Console.WriteLine($"Created '{outputPath}' with page count information.");
    }
}