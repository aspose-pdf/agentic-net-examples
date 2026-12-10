// Check PDF Encryption Status and Write to File
//
// Shows how to load a PDF using Aspose.Pdf, detect if it is encrypted, and write the encryption
// status to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string statusFilePath = "status.txt";

        bool isEncrypted = false;

        try
        {
            // Attempt to open the PDF without a password.
            // If it succeeds, the document is not encrypted.
            using (Document doc = new Document(inputPdfPath))
            {
                // No action needed; just confirming successful load.
                isEncrypted = false;
            }
        }
        catch (InvalidPasswordException)
        {
            // Thrown when the PDF requires a password.
            isEncrypted = true;
        }
        catch (Exception ex)
        {
            // Any other error (e.g., file not found) is written to the status file.
            File.WriteAllText(statusFilePath, $"Error: {ex.Message}");
            return;
        }

        string status = isEncrypted ? "Encrypted" : "Not Encrypted";
        File.WriteAllText(statusFilePath, status);
    }
}