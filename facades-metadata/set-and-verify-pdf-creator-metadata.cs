// Set and Verify PDF Creator Metadata
//
// Demonstrates loading a PDF with PdfFileInfo, setting the Creator metadata, saving the updated
// file, and verifying the value by reading it back and writing the result to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string verificationPath = "CreatorVerification.txt";
        const string newCreator = "MyApp Creator";

        // Ensure the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load PDF metadata using PdfFileInfo
        PdfFileInfo pdfInfo = new PdfFileInfo(inputPath);

        // Set the Creator property
        pdfInfo.Creator = newCreator;

        // Persist the changes to a new PDF file
        pdfInfo.Save(outputPath);

        // Reload the saved PDF to verify the Creator value
        PdfFileInfo verifyInfo = new PdfFileInfo(outputPath);
        string verifiedCreator = verifyInfo.Creator ?? string.Empty;

        // Record the verification result in a text file
        File.WriteAllText(verificationPath, $"Creator set to: {verifiedCreator}");

        Console.WriteLine($"Creator verification written to '{verificationPath}'.");
    }
}