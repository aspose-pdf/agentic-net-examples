// Export PDF Attachments to CSV
//
// Demonstrates opening a PDF with Aspose.Pdf, iterating over its embedded file attachments, and
// writing each attachment's name and description to a CSV file.
//
// Aspose.PDF for .NET 26.12.0 example (Attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string csvPath = "attachments.csv";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Open the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Prepare the CSV file for writing
            using (StreamWriter writer = new StreamWriter(csvPath, false, System.Text.Encoding.UTF8))
            {
                // Write CSV header
                writer.WriteLine("Name,Description");

                // Iterate over embedded files (FileSpecification objects)
                foreach (FileSpecification fileSpec in doc.EmbeddedFiles)
                {
                    // Escape commas and quotes in fields by surrounding with double quotes when needed
                    string name = EscapeCsv(fileSpec.Name);
                    string description = EscapeCsv(fileSpec.Description ?? string.Empty);
                    writer.WriteLine($"{name},{description}");
                }
            }
        }

        Console.WriteLine($"Attachment list written to '{csvPath}'.");
    }

    // Helper to escape CSV fields containing commas, quotes or newlines
    static string EscapeCsv(string field)
    {
        if (field.Contains('"'))
            field = field.Replace("\"", "\"\"");

        if (field.Contains(',') || field.Contains('"') || field.Contains('\n') || field.Contains('\r'))
            field = $"\"{field}\"";

        return field;
    }
}
