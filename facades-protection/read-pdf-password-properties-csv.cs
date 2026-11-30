using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string csvPath   = "passwordProperties.csv";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileInfo reads password information without opening the PDF content
            using (PdfFileInfo info = new PdfFileInfo(inputPath))
            {
                bool hasOpenPassword = info.HasOpenPassword;
                bool hasEditPassword = info.HasEditPassword;

                // Write results to CSV
                using (StreamWriter writer = new StreamWriter(csvPath, false))
                {
                    writer.WriteLine("HasOpenPassword,HasEditPassword");
                    writer.WriteLine($"{hasOpenPassword},{hasEditPassword}");
                }

                Console.WriteLine($"Password properties saved to '{csvPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}