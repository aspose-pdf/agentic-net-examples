// Extract PDF Creation and Modification Dates with PdfFileInfo
//
// Demonstrates loading a PDF using Aspose.Pdf.Facades.PdfFileInfo, reading the CreationDate and
// ModDate metadata, converting them to DateTime, and writing the values to a text file.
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
        const string outputTxt = "DatesInfo.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        try
        {
            // PdfFileInfo implements IDisposable, so wrap it in a using block.
            using (PdfFileInfo pdfInfo = new PdfFileInfo(inputPdf))
            {
                // The CreationDate and ModDate properties are strings in the PDF metadata.
                // Convert them to nullable DateTime values for safe formatting.
                DateTime? creationDate = ParsePdfDate(pdfInfo.CreationDate);
                DateTime? modDate = ParsePdfDate(pdfInfo.ModDate);

                // Prepare the text to be saved.
                string content = $"CreationDate: {(creationDate.HasValue ? creationDate.Value.ToString("o") : "N/A")}{Environment.NewLine}" +
                                 $"ModDate: {(modDate.HasValue ? modDate.Value.ToString("o") : "N/A")}";

                // Write the dates to the output text file.
                File.WriteAllText(outputTxt, content);
                Console.WriteLine($"Dates extracted and saved to '{outputTxt}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing PDF: {ex.Message}");
        }
    }

    /// <summary>
    /// Parses a PDF date string (e.g., "D:20231231120000+02'00'") into a nullable DateTime.
    /// Returns null if the string is null, empty, or cannot be parsed.
    /// </summary>
    private static DateTime? ParsePdfDate(string pdfDate)
    {
        if (string.IsNullOrWhiteSpace(pdfDate))
            return null;

        // PDF dates may start with the literal "D:" prefix. Remove it if present.
        string cleaned = pdfDate.StartsWith("D:") ? pdfDate.Substring(2) : pdfDate;

        // Try standard ISO formats first.
        if (DateTime.TryParse(cleaned, out DateTime dt))
            return dt;

        // Fallback: attempt to parse the PDF specific format.
        // Expected pattern: yyyyMMddHHmmssK (where K is the timezone offset like +02'00')
        // We'll replace the apostrophe with a colon to make it parsable.
        string normalized = cleaned.Replace("'", ":");
        string[] formats = {
            "yyyyMMddHHmmsszzz",
            "yyyyMMddHHmmss",
            "yyyyMMddHHmmssK",
            "yyyyMMddHHmmss+hhmm",
            "yyyyMMddHHmmss-hhmm"
        };
        if (DateTime.TryParseExact(normalized, formats, System.Globalization.CultureInfo.InvariantCulture,
                                   System.Globalization.DateTimeStyles.AssumeUniversal, out dt))
            return dt;

        // If all parsing attempts fail, return null.
        return null;
    }
}
