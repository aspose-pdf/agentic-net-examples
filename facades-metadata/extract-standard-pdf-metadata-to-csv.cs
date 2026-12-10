// Extract Standard PDF Metadata to CSV
//
// Demonstrates loading a PDF with PdfFileInfo, reading its standard metadata properties, and
// writing them to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "StandardMetadata.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // PdfFileInfo implements IDisposable, so wrap it in a using block
        using (PdfFileInfo info = new PdfFileInfo())
        {
            // Bind the PDF file to the PdfFileInfo object
            info.BindPdf(inputPdfPath);

            // Open a StreamWriter for the CSV output
            using (StreamWriter writer = new StreamWriter(outputCsvPath, false))
            {
                // Write CSV header
                writer.WriteLine("Property,Value");

                // Helper to write a line safely (escape commas and quotes)
                void WriteLine(string property, string value)
                {
                    // Replace double quotes with two double quotes and wrap the field in quotes
                    string escaped = (value ?? string.Empty).Replace("\"", "\"\"");
                    writer.WriteLine($"{property},\"{escaped}\"");
                }

                // Standard metadata properties supported by PdfFileInfo
                WriteLine("Title",            info.Title);
                WriteLine("Author",           info.Author);
                WriteLine("Subject",          info.Subject);
                WriteLine("Keywords",         info.Keywords);
                WriteLine("Creator",          info.Creator);
                WriteLine("Producer",         info.Producer);
                WriteLine("CreationDate",     info.CreationDate ?? string.Empty);
                WriteLine("ModificationDate", info.ModDate ?? string.Empty);
                // The following properties are not part of PdfFileInfo in Aspose.PDF 26.x and have been omitted:
                // Trapped, PdfVersion
                WriteLine("PageCount",        info.NumberOfPages.ToString());
            }
        }

        Console.WriteLine($"Standard metadata written to '{outputCsvPath}'.");
    }
}
