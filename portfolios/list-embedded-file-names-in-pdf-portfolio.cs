// List Embedded File Names in PDF Portfolio
//
// Loads a PDF portfolio, enumerates each embedded file, and writes both its UnicodeName and Name to
// a text report.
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
        const string reportPath = "names_report.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {pdfPath}");
            return;
        }

        // Load the PDF portfolio and enumerate embedded files
        using (Document doc = new Document(pdfPath))
        {
            // Ensure the document actually contains embedded files
            if (doc.EmbeddedFiles == null || doc.EmbeddedFiles.Count == 0)
            {
                Console.WriteLine("No embedded files found in the PDF.");
                return;
            }

            // Write the report
            using (StreamWriter writer = new StreamWriter(reportPath, false))
            {
                writer.WriteLine("UnicodeName\tName");
                foreach (FileSpecification fileSpec in doc.EmbeddedFiles)
                {
                    // UnicodeName may be null; fallback to empty string
                    string unicodeName = fileSpec.UnicodeName ?? string.Empty;
                    string name = fileSpec.Name ?? string.Empty;
                    writer.WriteLine($"{unicodeName}\t{name}");
                }
            }

            Console.WriteLine($"Report written to '{reportPath}'.");
        }
    }
}
