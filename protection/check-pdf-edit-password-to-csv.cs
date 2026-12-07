using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string csvPath   = "hasEditPassword.csv";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        bool hasEditPassword;

        // Attempt to open the PDF without providing any password.
        // If the document is protected (has a user or owner password),
        // Aspose.Pdf throws InvalidPasswordException.
        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Successfully opened without a password → no edit password set.
                hasEditPassword = false;
            }
        }
        catch (InvalidPasswordException)
        {
            // Opening failed due to password protection.
            hasEditPassword = true;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Unexpected error: {ex.Message}");
            return;
        }

        // Write the result to a CSV file.
        try
        {
            using (StreamWriter writer = new StreamWriter(csvPath, false))
            {
                writer.WriteLine("HasEditPassword");
                writer.WriteLine(hasEditPassword ? "True" : "False");
            }

            Console.WriteLine($"Result written to '{csvPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to write CSV: {ex.Message}");
        }
    }
}