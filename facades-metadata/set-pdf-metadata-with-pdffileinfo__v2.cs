// Set PDF Metadata Using PdfFileInfo Facade
//
// Demonstrates loading a PDF with PdfFileInfo, setting the Author and Title properties, adding a
// custom metadata entry, and saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "AuthorTitleProject.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load PDF metadata using the Facades API
        PdfFileInfo pdfInfo = new PdfFileInfo(inputPath);

        // Set standard document properties
        pdfInfo.Author = "John Doe";
        pdfInfo.Title  = "Sample Document";

        // Add a custom metadata entry
        pdfInfo.SetMetaInfo("Project", "Beta");

        // Save the PDF with the updated metadata
        pdfInfo.Save(outputPath);

        Console.WriteLine($"PDF saved with updated metadata to '{outputPath}'.");
    }
}