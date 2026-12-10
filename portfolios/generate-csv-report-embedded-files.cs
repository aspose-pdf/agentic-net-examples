// Generate CSV Report of Embedded Files in a PDF
//
// The example loads a PDF, iterates through its embedded file collection, extracts each file's name
// and size, and writes the information to a CSV report.
//
// Aspose.PDF for .NET 26.11.0 example (Portfolios), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputCsvPath = "embedded_files_report.csv";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block to ensure proper disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Prepare a StringWriter for CSV content
            using (StringWriter csvWriter = new StringWriter())
            {
                // Write CSV header
                csvWriter.WriteLine("Name,Size");

                // Iterate over the embedded files collection
                foreach (FileSpecification fileSpec in doc.EmbeddedFiles)
                {
                    // Retrieve the file name
                    string name = fileSpec.Name;

                    // Retrieve the file size. Prefer the size stored in Params if available;
                    // otherwise fall back to the length of the Contents stream (if seekable).
                    long size = 0;
                    if (fileSpec.Params != null && fileSpec.Params.Size > 0)
                    {
                        size = fileSpec.Params.Size;
                    }
                    else if (fileSpec.Contents != null && fileSpec.Contents.CanSeek)
                    {
                        size = fileSpec.Contents.Length;
                    }

                    // Escape commas in the name if necessary
                    if (name.Contains(","))
                        name = $"\"{name}\"";

                    csvWriter.WriteLine($"{name},{size}");
                }

                // Write the CSV content to the output file
                File.WriteAllText(outputCsvPath, csvWriter.ToString());
            }
        }

        Console.WriteLine($"Embedded files report generated at '{outputCsvPath}'.");
    }
}
