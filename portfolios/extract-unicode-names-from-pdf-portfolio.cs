// Extract Unicode Names of Embedded Files from PDF Portfolio
//
// Loads a PDF portfolio, enumerates its embedded files and writes each file's UnicodeName (or
// fallback Name) to a UTF‑8 text file.
//
// Aspose.PDF for .NET 26.11.0 example (Portfolios), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "portfolio.pdf";
        const string outputPath = "unicode_names.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        try
        {
            // Load the PDF portfolio; Document implements IDisposable, so wrap in using
            using (Document doc = new Document(pdfPath))
            {
                // If there are no embedded files, create an empty output file
                if (doc.EmbeddedFiles == null || doc.EmbeddedFiles.Count == 0)
                {
                    File.WriteAllText(outputPath, string.Empty);
                    Console.WriteLine("No embedded files found.");
                    return;
                }

                // Write each UnicodeName (or fallback Name) to the text file (UTF‑8 encoding)
                using (StreamWriter writer = new StreamWriter(outputPath, false, System.Text.Encoding.UTF8))
                {
                    foreach (FileSpecification fileSpec in doc.EmbeddedFiles)
                    {
                        // UnicodeName may be null; fall back to the regular Name if needed
                        string name = fileSpec.UnicodeName ?? fileSpec.Name ?? string.Empty;
                        writer.WriteLine(name);
                    }
                }

                Console.WriteLine($"Unicode names saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
