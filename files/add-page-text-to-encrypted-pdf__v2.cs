// Add Page and Text to Encrypted PDF
//
// Shows how to open an encrypted PDF with a password using Aspose.Pdf, add a new page, insert a
// text fragment, and save the updated document.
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
        const string inputPath = "EncryptedF.pdf";
        const string outputPath = "EncryptedFAdded.pdf";
        const string password = "pwd";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Open the encrypted PDF using the provided password
            using (Document doc = new Document(inputPath, password))
            {
                // Add a new page (Aspose.Pdf uses 1‑based indexing)
                Page newPage = doc.Pages.Add();

                // Insert the desired text into the new page
                TextFragment fragment = new TextFragment("Secure Insert");
                newPage.Paragraphs.Add(fragment);

                // Save the updated document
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