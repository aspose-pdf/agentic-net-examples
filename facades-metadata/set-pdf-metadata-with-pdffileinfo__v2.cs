using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "AuthorTitleProject.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF file information
            PdfFileInfo info = new PdfFileInfo(inputPath);

            // Set standard metadata
            info.Author = "Author";
            info.Title  = "Title";

            // Set custom metadata entry
            info.SetMetaInfo("Project", "Beta");

            // Save the PDF with updated metadata
            info.Save(outputPath);

            Console.WriteLine($"PDF saved with updated metadata to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}