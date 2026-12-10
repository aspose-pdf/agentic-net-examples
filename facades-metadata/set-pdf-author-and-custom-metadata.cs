// Set PDF Author and Custom Metadata using PdfFileInfo
//
// Shows how to load a PDF with PdfFileInfo, assign the Author property, add a custom metadata
// entry, and save the updated document.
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
        const string outputPath = "AuthorTeamAlpha.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load PDF metadata using PdfFileInfo facade
        using (PdfFileInfo fileInfo = new PdfFileInfo())
        {
            // Bind the source PDF
            fileInfo.BindPdf(inputPath);

            // Set the standard Author property directly (PdfFileInfo has no GetInfo/SetInfo methods)
            fileInfo.Author = "AuthorName"; // replace with the desired author name

            // Add a custom metadata entry
            fileInfo.SetMetaInfo("Team", "Alpha");

            // Save the updated PDF to a new file
            fileInfo.Save(outputPath);
        }

        Console.WriteLine($"Metadata updated and saved to '{outputPath}'.");
    }
}
