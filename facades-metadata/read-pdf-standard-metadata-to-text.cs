using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputTxtPath = "SeparateMetadata.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // PdfFileInfo implements IDisposable, so wrap it in a using block
        using (PdfFileInfo info = new PdfFileInfo())
        {
            // Bind the PDF file to the PdfFileInfo instance
            info.BindPdf(inputPdfPath);

            // Collect standard metadata properties that are available in PdfFileInfo
            string[] lines =
            {
                $"Title: {info.Title}",
                $"Author: {info.Author}",
                $"Subject: {info.Subject}",
                $"Keywords: {info.Keywords}",
                $"Creator: {info.Creator}",
                $"Producer: {info.Producer}",
                $"CreationDate: {info.CreationDate}"
                // ModificationDate is not exposed by PdfFileInfo in this version; it can be obtained via XMP metadata if needed.
            };

            // Write each property to the output text file
            File.WriteAllLines(outputTxtPath, lines);
        }

        Console.WriteLine($"Metadata written to '{outputTxtPath}'.");
    }
}
