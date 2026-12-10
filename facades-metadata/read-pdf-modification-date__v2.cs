// Read PDF Modification Date and Save to Text File
//
// Demonstrates how to load a PDF with Aspose.Pdf.Facades.PdfFileInfo, extract the ModDate metadata,
// convert it to a DateTime, and write the result to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Globalization;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "ModificationDate.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        try
        {
            // PdfFileInfo implements IDisposable; wrap it in a using block for deterministic disposal.
            using (PdfFileInfo info = new PdfFileInfo(pdfPath))
            {
                // ModDate is returned as a string (PDF date format). Convert it to DateTime.
                string modDateString = info.ModDate;
                // Try to parse using the PDF date format "D:yyyyMMddHHmmssK"; fallback to generic parsing.
                DateTime modDate;
                if (!DateTime.TryParseExact(modDateString,
                                            "'D:'yyyyMMddHHmmssK",
                                            CultureInfo.InvariantCulture,
                                            DateTimeStyles.None,
                                            out modDate))
                {
                    // If the exact format fails, fall back to a more permissive parse.
                    DateTime.TryParse(modDateString, out modDate);
                }

                // Write the date to a text file in ISO 8601 format.
                string content = $"Modification Date: {modDate:O}";
                File.WriteAllText(outputPath, content);

                Console.WriteLine($"Modification date written to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
