// Set and Extract PDF Keywords using PdfFileInfo
//
// Demonstrates loading a PDF with PdfFileInfo, setting the Keywords metadata, saving the updated
// file, and writing the extracted keywords to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf      = "input.pdf";
        const string outputPdf     = "output_updated.pdf";
        const string keywordsFile  = "KeywordsExtract.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load PDF metadata using PdfFileInfo (implements IDisposable)
        using (PdfFileInfo pdfInfo = new PdfFileInfo())
        {
            // Associate the PDF file with the PdfFileInfo instance
            pdfInfo.BindPdf(inputPdf);

            // Set the Keywords property
            pdfInfo.Keywords = "Aspose PDF, Accessibility, Example";

            // Save the updated PDF (optional, creates a new file with the new keywords)
            pdfInfo.Save(outputPdf);

            // Retrieve the Keywords property
            string extractedKeywords = pdfInfo.Keywords ?? string.Empty;

            // Write the extracted keywords to a text file
            File.WriteAllText(keywordsFile, extractedKeywords);
        }

        Console.WriteLine($"Keywords extracted to '{keywordsFile}'. Updated PDF saved as '{outputPdf}'.");
    }
}