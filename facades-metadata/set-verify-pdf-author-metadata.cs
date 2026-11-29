using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string checkFile = "AuthorCheck.txt";
        const string newAuthor = "John Doe";

        // Ensure the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load PDF metadata, set the Author, and save the modified PDF
        PdfFileInfo pdfInfo = new PdfFileInfo(inputPath);
        pdfInfo.Author = newAuthor;
        pdfInfo.Save(outputPath);

        // Reload the saved PDF to verify the Author property
        PdfFileInfo verifyInfo = new PdfFileInfo(outputPath);
        string authorValue = verifyInfo.Author ?? string.Empty;

        // Record the verification result in a text file
        try
        {
            File.WriteAllText(checkFile, $"Author: {authorValue}");
            Console.WriteLine($"Author verification written to {checkFile}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to write verification file: {ex.Message}");
        }
    }
}