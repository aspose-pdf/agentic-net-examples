// Update PDF Keywords Metadata Using PdfFileInfo Stream
//
// Demonstrates how to open a PDF from a read‑only stream with Aspose.Pdf.Facades.PdfFileInfo,
// modify the Keywords metadata field, and save the updated document to a new file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string newKeywords = "Confidential; Sample";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Open the PDF file as a read‑only stream
        using (FileStream pdfStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            // Initialize PdfFileInfo with the stream containing PDF data
            PdfFileInfo fileInfo = new PdfFileInfo(pdfStream);

            // Update the Keywords metadata field
            fileInfo.Keywords = newKeywords;

            // Save the PDF with the updated metadata to a new file
            fileInfo.Save(outputPath);
        }

        Console.WriteLine($"Keywords updated and saved to '{outputPath}'.");
    }
}