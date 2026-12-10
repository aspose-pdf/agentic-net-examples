// Export PDF Document Info to CSV
//
// Shows how to read a PDF's metadata using Aspose.Pdf's DocumentInfo object and write the extracted
// fields to a CSV file.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string csvPath   = "InfoExport.csv";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Access the DocumentInfo object
                DocumentInfo info = doc.Info;

                // Prepare CSV header
                string[] headers = new[]
                {
                    "Title",
                    "Author",
                    "Subject",
                    "Keywords",
                    "Creator",
                    "Producer",
                    "CreationDate",
                    "ModDate"
                };

                // Extract values, handling possible empty dates
                string creationDate = info.CreationDate != DateTime.MinValue
                    ? info.CreationDate.ToString("s")
                    : string.Empty;

                string modDate = info.ModDate != DateTime.MinValue
                    ? info.ModDate.ToString("s")
                    : string.Empty;

                string[] values = new[]
                {
                    info.Title ?? string.Empty,
                    info.Author ?? string.Empty,
                    info.Subject ?? string.Empty,
                    info.Keywords ?? string.Empty,
                    info.Creator ?? string.Empty,
                    info.Producer ?? string.Empty,
                    creationDate,
                    modDate
                };

                // Write CSV file
                using (StreamWriter writer = new StreamWriter(csvPath, false))
                {
                    // Write header line
                    writer.WriteLine(string.Join(",", headers));

                    // Write data line (escape commas if needed)
                    for (int i = 0; i < values.Length; i++)
                    {
                        // Simple CSV escaping: wrap in double quotes if value contains a comma or quote
                        string val = values[i];
                        if (val.Contains("\""))
                            val = val.Replace("\"", "\"\""); // escape quotes

                        if (val.Contains(",") || val.Contains("\""))
                            val = $"\"{val}\"";

                        values[i] = val;
                    }

                    writer.WriteLine(string.Join(",", values));
                }

                Console.WriteLine($"Document metadata exported to '{csvPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}