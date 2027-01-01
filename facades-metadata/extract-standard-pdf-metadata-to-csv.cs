// Extract Standard PDF Metadata to CSV
//
// Shows how to use Aspose.Pdf.Facades.PdfFileInfo to read a PDF's standard metadata fields and
// write them into a CSV file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "StandardMetadata.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Error: File not found – {inputPdfPath}");
            return;
        }

        // PdfFileInfo implements IDisposable, so wrap it in a using block.
        using (PdfFileInfo info = new PdfFileInfo(inputPdfPath))
        {
            // Convert the Header dictionary (if any) to a readable string.
            string headerString = info.Header != null && info.Header.Any()
                ? string.Join("; ", info.Header.Select(kv => $"{kv.Key}={kv.Value}"))
                : string.Empty;

            // Collect standard metadata properties that are available in PdfFileInfo.
            var metadata = new (string Name, string Value)[]
            {
                ("Title",            info.Title ?? string.Empty),
                ("Author",           info.Author ?? string.Empty),
                ("Subject",          info.Subject ?? string.Empty),
                ("Keywords",         info.Keywords ?? string.Empty),
                ("Creator",          info.Creator ?? string.Empty),
                ("Producer",         info.Producer ?? string.Empty),
                ("CreationDate",     info.CreationDate ?? string.Empty),
                ("ModDate",          info.ModDate ?? string.Empty),
                ("Header",           headerString),
                // PdfVersion and Trapped are not part of the PdfFileInfo API in the current version,
                // so they are omitted to keep the code compile‑time safe.
            };

            // Write CSV file.
            using (StreamWriter writer = new StreamWriter(outputCsvPath, false, System.Text.Encoding.UTF8))
            {
                // Header
                writer.WriteLine("Property,Value");

                foreach (var (Name, Value) in metadata)
                {
                    // Escape double quotes by doubling them and wrap the field in quotes if needed.
                    string escapedValue = Value.Contains('"') ? Value.Replace("\"", "\"\"") : Value;
                    if (escapedValue.Contains(',') || escapedValue.Contains('"') || escapedValue.Contains('\n'))
                        escapedValue = $"\"{escapedValue}\"";

                    writer.WriteLine($"{Name},{escapedValue}");
                }
            }

            Console.WriteLine($"Standard metadata written to '{outputCsvPath}'.");
        }
    }
}
