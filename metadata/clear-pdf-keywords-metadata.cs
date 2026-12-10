// Clear PDF Keywords Metadata and Verify
//
// Demonstrates how to remove the Keywords metadata from a PDF using Aspose.Pdf, save the updated
// document, and verify the change by writing a result file.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string verificationPath = "KeywordsCleared.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF, clear the Keywords metadata, and save the result.
        using (Document doc = new Document(inputPath))
        {
            doc.Info.Keywords = string.Empty; // Clear Keywords
            doc.Save(outputPath);              // Save as PDF
        }

        // Verify that Keywords are cleared and write the verification result.
        using (Document verifyDoc = new Document(outputPath))
        {
            string keywords = verifyDoc.Info.Keywords ?? string.Empty;
            string verification = $"Keywords cleared: {(string.IsNullOrEmpty(keywords) ? "Yes" : "No")}";
            File.WriteAllText(verificationPath, verification);
        }

        Console.WriteLine("Keywords cleared and verification written.");
    }
}