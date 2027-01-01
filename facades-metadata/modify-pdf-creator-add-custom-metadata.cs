// Update PDF Creator and Add Custom Metadata
//
// Demonstrates how to load a PDF with PdfFileInfo, modify the standard Creator field, add a custom
// metadata entry, and save the updated document.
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
        const string outputPath = "CreatorDeptLegal.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load PDF metadata, modify and save
        using (PdfFileInfo pdfInfo = new PdfFileInfo(inputPath))
        {
            // Update the standard Creator field
            pdfInfo.Creator = "MyCompany Creator";

            // Add a custom metadata entry
            pdfInfo.SetMetaInfo("Dept", "Legal");

            // Save the PDF with the new metadata
            pdfInfo.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved as '{outputPath}'.");
    }
}