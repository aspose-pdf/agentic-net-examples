// Add Page Numbers Starting from 5 Using PdfFileStamp
//
// Demonstrates how to bind a PDF, set the starting page number to 5, add page numbers to all pages,
// and save the stamped document using Aspose.Pdf.Facades.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "start5.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfFileStamp implements IDisposable – use a using block for deterministic disposal
        using (PdfFileStamp stamp = new PdfFileStamp())
        {
            // Load the target PDF
            stamp.BindPdf(inputPath);

            // Set the first page number to start from 5
            stamp.StartingNumber = 5;

            // Retrieve total page count via PdfFileInfo (PdfFileStamp has no TotalPages property)
            int totalPages;
            using (PdfFileInfo info = new PdfFileInfo(inputPath))
            {
                totalPages = info.NumberOfPages;
            }

            // Add page numbers to all pages (stamp applies to all pages by default)
            stamp.AddPageNumber("{0}", 1, totalPages);

            // Save the stamped document
            stamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
