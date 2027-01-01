// Set and Retrieve Custom PDF Metadata
//
// Demonstrates how to load a PDF with Aspose.Pdf.Facades.PdfFileInfo, add a custom metadata entry,
// read it back, and persist the value to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "ReviewStatus.txt";

        // Verify the source PDF exists
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load PDF file information (metadata handling) via PdfFileInfo
        PdfFileInfo pdfInfo = new PdfFileInfo(inputPdfPath);

        // Add or update a custom metadata entry: Review = Pending
        pdfInfo.SetMetaInfo("Review", "Pending");

        // Retrieve the value we just set
        string reviewStatus = pdfInfo.GetMetaInfo("Review");

        // Persist the retrieved metadata to a text file
        File.WriteAllText(outputTxtPath, reviewStatus ?? string.Empty);

        Console.WriteLine($"Metadata 'Review' saved to '{outputTxtPath}'.");
    }
}