// Generate PDF Metadata Report in Markdown
//
// Loads a PDF file, extracts its metadata fields via Aspose.Pdf, and writes a formatted Markdown
// report. Demonstrates simple use of the Document and DocumentInfo APIs.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputMdPath = "MetadataReport.md";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Access the document's information fields
            var info = doc.Info;

            // Build a Markdown string with the available fields
            string markdown = $"# PDF Metadata Report{Environment.NewLine}{Environment.NewLine}" +
                              $"**Title:** {info.Title}{Environment.NewLine}{Environment.NewLine}" +
                              $"**Author:** {info.Author}{Environment.NewLine}{Environment.NewLine}" +
                              $"**Subject:** {info.Subject}{Environment.NewLine}{Environment.NewLine}" +
                              $"**Keywords:** {info.Keywords}{Environment.NewLine}{Environment.NewLine}" +
                              $"**Creator:** {info.Creator}{Environment.NewLine}{Environment.NewLine}" +
                              $"**Producer:** {info.Producer}{Environment.NewLine}{Environment.NewLine}" +
                              $"**Creation Date:** {info.CreationDate}{Environment.NewLine}{Environment.NewLine}" +
                              $"**Modification Date:** {info.ModDate}{Environment.NewLine}{Environment.NewLine}" +
                              $"**Trapped:** {info.Trapped}{Environment.NewLine}";

            // Write the Markdown content to the output file
            File.WriteAllText(outputMdPath, markdown);
        }

        Console.WriteLine($"Metadata report saved to '{outputMdPath}'.");
    }
}
