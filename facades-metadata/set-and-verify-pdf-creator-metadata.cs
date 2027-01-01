// Using PdfFileInfo, load a PDF, set Creator, then verify Creator using property and record in
// CreatorVerification.txt.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "modified.pdf";
        const string verificationPath = "CreatorVerification.txt";
        const string newCreator = "MyApp Creator";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load PDF file info, set Creator, and save changes
        using (PdfFileInfo pdfInfo = new PdfFileInfo())
        {
            pdfInfo.BindPdf(inputPath);
            pdfInfo.Creator = newCreator;
            pdfInfo.Save(outputPath);
        }

        // Verify that the Creator property was set correctly
        string verifiedCreator;
        using (PdfFileInfo verifyInfo = new PdfFileInfo())
        {
            verifyInfo.BindPdf(outputPath);
            verifiedCreator = verifyInfo.Creator;
        }

        // Record verification result in a text file
        try
        {
            string result = verifiedCreator == newCreator
                ? $"Creator verification passed: \"{verifiedCreator}\""
                : $"Creator verification failed: expected \"{newCreator}\", found \"{verifiedCreator}\"";

            File.WriteAllText(verificationPath, result);
            Console.WriteLine($"Verification written to {verificationPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error writing verification file: {ex.Message}");
        }
    }
}