using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "FullMetadata.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfFileInfo implements IDisposable – wrap it in a using block
        using (PdfFileInfo pdfInfo = new PdfFileInfo())
        {
            // Bind the existing PDF file
            pdfInfo.BindPdf(inputPath);

            // Set metadata properties simultaneously
            pdfInfo.Author   = "John Doe";
            pdfInfo.Title    = "Sample Document";
            pdfInfo.Keywords = "Aspose, PDF, Metadata";

            // Save the PDF with the updated metadata
            pdfInfo.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with full metadata to '{outputPath}'.");
    }
}