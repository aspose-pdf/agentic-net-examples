// Read PDF Modification Date and Log It
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileInfo to read the ModDate property of a PDF
// without loading the full document, and then appends the retrieved date to a log file.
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
        const string logPath = "ModificationLog.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // PdfFileInfo provides access to document properties without loading the full PDF.
        using (PdfFileInfo info = new PdfFileInfo(pdfPath))
        {
            // ModDate is returned as a string. Convert it to DateTime? safely.
            string modDateStr = info.ModDate;
            DateTime? modDate = null;
            if (!string.IsNullOrEmpty(modDateStr))
            {
                if (DateTime.TryParse(modDateStr, out DateTime parsed))
                {
                    modDate = parsed;
                }
            }

            if (modDate.HasValue)
            {
                string entry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - PDF Modified: {modDate.Value:yyyy-MM-dd HH:mm:ss}{Environment.NewLine}";
                try
                {
                    File.AppendAllText(logPath, entry);
                    Console.WriteLine($"Appended modification date to '{logPath}'.");
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Failed to write log: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("ModDate not available or could not be parsed in the PDF.");
            }
        }
    }
}
