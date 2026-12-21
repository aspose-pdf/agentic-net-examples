// Check PDF Encryption Status
//
// Loads a PDF file, determines whether it is encrypted by attempting to open it without a password,
// and writes the result to a status text file.
//
// Aspose.PDF for .NET 26.12.0 example (Encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string statusFilePath = "status.txt";

        if (!File.Exists(inputPdfPath))
        {
            File.WriteAllText(statusFilePath, "File not found");
            return;
        }

        try
        {
            // Load the PDF without a password. If it succeeds, the file is not encrypted.
            using (Document doc = new Document(inputPdfPath))
            {
                File.WriteAllText(statusFilePath, "Not encrypted");
            }
        }
        catch (InvalidPasswordException)
        {
            // The document requires a password → it is encrypted.
            File.WriteAllText(statusFilePath, "Encrypted");
        }
        catch (Exception ex)
        {
            // Any other error (corrupted file, missing permissions, etc.).
            File.WriteAllText(statusFilePath, $"Error: {ex.Message}");
        }
    }
}