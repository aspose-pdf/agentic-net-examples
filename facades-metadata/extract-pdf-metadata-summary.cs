// Extract PDF Metadata and Write Summary
//
// Shows how to load a PDF with Aspose.Pdf.Facades.PdfFileInfo, read the Subject, Author, and
// CreationDate properties, and save the information to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string summaryPath = "SummaryInfo.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // PdfFileInfo implements IDisposable, so wrap it in a using block.
        using (PdfFileInfo info = new PdfFileInfo(pdfPath))
        {
            // Read the required metadata fields.
            string subject = info.Subject ?? string.Empty;
            string author = info.Author ?? string.Empty;
            // CreationDate is a string; use it directly if present.
            string creationDate = info.CreationDate ?? string.Empty;

            // Compile the summary text.
            string summary = $"Subject: {subject}{Environment.NewLine}" +
                             $"Author: {author}{Environment.NewLine}" +
                             $"CreationDate: {creationDate}{Environment.NewLine}";

            // Write the summary to a text file.
            File.WriteAllText(summaryPath, summary);
            Console.WriteLine($"Summary written to '{summaryPath}'.");
        }
    }
}
