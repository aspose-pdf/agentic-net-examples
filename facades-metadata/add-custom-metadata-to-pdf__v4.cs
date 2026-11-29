using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "ReviewStatus.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load PDF file information
        PdfFileInfo pdfInfo = new PdfFileInfo();
        pdfInfo.BindPdf(inputPath);

        // Add custom metadata entry
        pdfInfo.SetMetaInfo("Review", "Pending");

        // Retrieve the metadata value
        string reviewStatus = pdfInfo.GetMetaInfo("Review");

        // Store the retrieved value in a text file
        File.WriteAllText(outputPath, reviewStatus);

        Console.WriteLine($"Metadata 'Review' saved to '{outputPath}'.");
    }
}