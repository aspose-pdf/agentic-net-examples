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

        try
        {
            // PdfFileInfo implements IDisposable, so wrap it in a using block.
            using (PdfFileInfo info = new PdfFileInfo(pdfPath))
            {
                // Read the required metadata properties.
                string subject = info.Subject ?? string.Empty;
                string author = info.Author ?? string.Empty;
                // CreationDate is exposed as a string (not a nullable DateTime).
                string creationDate = info.CreationDate ?? string.Empty;

                // Build the summary content.
                string summary = $"Subject: {subject}{Environment.NewLine}" +
                                 $"Author: {author}{Environment.NewLine}" +
                                 $"CreationDate: {creationDate}{Environment.NewLine}";

                // Write the summary to a text file.
                File.WriteAllText(summaryPath, summary);
                Console.WriteLine($"Summary written to '{summaryPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing PDF: {ex.Message}");
        }
    }
}
