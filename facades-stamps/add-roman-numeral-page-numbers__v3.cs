using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "romanAllNum.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Create a PdfFileStamp, bind the source PDF, configure Roman numeral page numbers, and save.
        var pdfStamp = new PdfFileStamp();
        pdfStamp.BindPdf(inputPath);
        pdfStamp.NumberingStyle = NumberingStyle.NumeralsRomanUppercase; // Roman uppercase style
        pdfStamp.StartingNumber = 1;                                      // start at 1
        pdfStamp.AddPageNumber("#"); // "#" is replaced by the page number on each page
        pdfStamp.Save(outputPath);
        pdfStamp.Close();

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
