using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "CompleteStandardMetadata.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfFileInfo implements IDisposable, so wrap it in a using block.
        using (PdfFileInfo pdfInfo = new PdfFileInfo(inputPath))
        {
            // Set standard metadata properties.
            pdfInfo.Author   = "John Doe";
            pdfInfo.Title    = "Sample Document";
            pdfInfo.Keywords = "Aspose, PDF, Metadata";
            pdfInfo.Creator  = "My Application";

            // Save the PDF with the updated metadata.
            pdfInfo.Save(outputPath);
        }

        Console.WriteLine($"Metadata updated and saved to '{outputPath}'.");
    }
}