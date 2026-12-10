// Check PDF for Open Password and Export Result to CSV
//
// Demonstrates how to determine whether a PDF is protected with an open (user) password using
// Aspose.Pdf and write the boolean result to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Protection), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "hasOpenPassword.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        bool hasOpenPassword = false;

        try
        {
            // Attempt to load the PDF without a password.
            // If the document is protected with an open (user) password,
            // Aspose.Pdf will throw InvalidPasswordException.
            using (Document doc = new Document(inputPdfPath))
            {
                // Loading succeeded – the document does NOT require an open password.
                // No additional property is needed; keep hasOpenPassword = false.
            }
        }
        catch (InvalidPasswordException)
        {
            // The document could not be opened without a password, therefore it has an open password.
            hasOpenPassword = true;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing PDF: {ex.Message}");
            return;
        }

        // Write the result to a CSV file.
        try
        {
            using (StreamWriter writer = new StreamWriter(outputCsvPath, false, Encoding.UTF8))
            {
                writer.WriteLine("HasOpenPassword");
                writer.WriteLine(hasOpenPassword);
            }

            Console.WriteLine($"Result written to '{outputCsvPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error writing CSV: {ex.Message}");
        }
    }
}
