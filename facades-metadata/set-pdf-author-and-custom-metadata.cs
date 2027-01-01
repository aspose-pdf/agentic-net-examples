// Set Author and Custom Metadata in PDF using PdfFileInfo
//
// Demonstrates loading a PDF with PdfFileInfo, setting the Author property, adding a custom
// metadata entry, and saving the updated document to a new file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "AuthorTeamAlpha.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileInfo implements IDisposable, so wrap it in a using block
            using (PdfFileInfo pdfInfo = new PdfFileInfo(inputPath))
            {
                // Set standard Author metadata
                pdfInfo.Author = "Author";

                // Add custom metadata entry: Team = Alpha
                pdfInfo.SetMetaInfo("Team", "Alpha");

                // Save the updated PDF to a new file
                pdfInfo.Save(outputPath);
            }

            Console.WriteLine($"PDF saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}