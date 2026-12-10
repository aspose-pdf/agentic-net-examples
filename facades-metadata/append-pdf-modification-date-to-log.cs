// Append PDF Modification Date to Log File
//
// Demonstrates loading a PDF with PdfFileInfo, extracting its ModDate metadata, and appending the
// formatted date to a text log file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths for the PDF and the log file
        const string pdfPath = "input.pdf";
        const string logPath = "ModificationLog.txt";

        // Verify the PDF exists before proceeding
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        try
        {
            // Load PDF information using the Facades API
            PdfFileInfo pdfInfo = new PdfFileInfo(pdfPath);

            // Retrieve the modification date (ModDate) from the PDF metadata.
            // PdfFileInfo.ModDate returns a string, so we need to parse it to DateTime.
            string modDateString = pdfInfo.ModDate;
            DateTime modDate;
            // Try to parse using the standard PDF date format ("D:yyyyMMddHHmmssZ")
            if (!DateTime.TryParseExact(modDateString,
                                        "'D:'yyyyMMddHHmmssK",
                                        System.Globalization.CultureInfo.InvariantCulture,
                                        System.Globalization.DateTimeStyles.AssumeUniversal,
                                        out modDate))
            {
                // Fallback to generic parsing if the exact format fails
                if (!DateTime.TryParse(modDateString, out modDate))
                {
                    // If parsing still fails, use the current time as a safe default
                    modDate = DateTime.Now;
                }
            }

            // Prepare a line to append to the log file
            string logEntry = $"{Path.GetFileName(pdfPath)} - Modified: {modDate:yyyy-MM-dd HH:mm:ss}{Environment.NewLine}";

            // Append the modification date to the log file (creates the file if it does not exist)
            File.AppendAllText(logPath, logEntry);

            Console.WriteLine("Modification date appended to log.");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
