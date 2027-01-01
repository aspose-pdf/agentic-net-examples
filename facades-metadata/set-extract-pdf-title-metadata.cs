// Set and Retrieve PDF Title Metadata
//
// Shows how to load a PDF with PdfFileInfo, assign a new Title, save the file, then read the Title
// back and write it to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "output.pdf";
        const string titleFile = "TitleExtract.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load PDF metadata, set a new title, and save the PDF
        using (PdfFileInfo pdfInfo = new PdfFileInfo())
        {
            pdfInfo.BindPdf(inputPdf);          // Attach to the source PDF
            pdfInfo.Title = "My New Title";     // Set the Title property
            pdfInfo.Save(outputPdf);            // Persist changes (can overwrite original if desired)
        }

        // Re-open the saved PDF to read back the Title property
        string extractedTitle;
        using (PdfFileInfo pdfInfo = new PdfFileInfo())
        {
            pdfInfo.BindPdf(outputPdf);
            extractedTitle = pdfInfo.Title;     // Retrieve the Title
        }

        // Write the extracted title to a text file
        File.WriteAllText(titleFile, extractedTitle ?? string.Empty);
        Console.WriteLine($"Title extracted and written to {titleFile}");
    }
}