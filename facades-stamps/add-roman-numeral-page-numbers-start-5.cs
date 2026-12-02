using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "romanStart5.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfFileStamp implements IDisposable, so we use a using block.
        using (PdfFileStamp stamp = new PdfFileStamp())
        {
            // Bind the target PDF.
            stamp.BindPdf(inputPath);

            // Use uppercase Roman numerals for page numbers.
            stamp.NumberingStyle = NumberingStyle.NumeralsRomanUppercase;

            // Add page numbers to all pages (endPage = 0 means till the last page),
            // starting at page number 5, incrementing by 1.
            // The last argument is opacity (float). Use 1f for fully opaque.
            stamp.AddPageNumber("Page #", 1, 0, 5, 1, 1f);

            // Save the stamped PDF.
            stamp.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
