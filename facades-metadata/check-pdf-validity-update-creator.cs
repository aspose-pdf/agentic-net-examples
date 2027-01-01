// Update PDF Creator Metadata and Verify PDF File Type
//
// Shows how to load a PDF using PdfFileInfo, check the IsPdfFile flag, modify the Creator metadata,
// and write the results to a text file.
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
        const string outputTxtPath = "CreatorCheck.txt";
        const string newCreator = "MyApp Creator";

        // Ensure the source PDF exists
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load PDF file information and modify it
        using (PdfFileInfo pdfInfo = new PdfFileInfo(inputPdfPath))
        {
            // Verify that the file is recognized as a PDF
            bool isPdf = pdfInfo.IsPdfFile;

            // Update the Creator metadata field
            pdfInfo.Creator = newCreator;

            // Persist the changes back to the original file
            pdfInfo.Save(inputPdfPath);

            // Write verification results to a text file
            string[] lines =
            {
                $"IsPdfFile: {isPdf}",
                $"Creator: {pdfInfo.Creator}"
            };
            File.WriteAllLines(outputTxtPath, lines);
        }

        Console.WriteLine($"Creator updated and results saved to '{outputTxtPath}'.");
    }
}