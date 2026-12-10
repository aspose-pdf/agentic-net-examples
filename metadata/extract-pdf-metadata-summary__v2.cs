// Extract PDF Document Metadata to Text Summary
//
// The example loads a PDF file, reads its built‑in and custom metadata via Aspose.Pdf, and writes a
// plain‑text summary to a file.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Path to the source PDF file
        const string pdfPath = "input.pdf";

        // Path for the output summary text file
        const string summaryPath = "InfoSummary.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // Access the document information (metadata)
            DocumentInfo info = doc.Info;

            // Build a plain‑text summary of the available fields
            string summary = $"Title:            {info.Title ?? "(none)"}{Environment.NewLine}" +
                             $"Author:           {info.Author ?? "(none)"}{Environment.NewLine}" +
                             $"Subject:          {info.Subject ?? "(none)"}{Environment.NewLine}" +
                             $"Keywords:         {info.Keywords ?? "(none)"}{Environment.NewLine}" +
                             $"Creator:          {info.Creator ?? "(none)"}{Environment.NewLine}" +
                             $"Producer:         {info.Producer ?? "(none)"}{Environment.NewLine}" +
                             $"Creation Date:    {info.CreationDate.ToString()}{Environment.NewLine}" +
                             $"Modification Date:{info.ModDate.ToString()}{Environment.NewLine}" +
                             $"Trapped:          {info.Trapped?.ToString() ?? "(none)"}{Environment.NewLine}" +
                             "Custom Metadata:" + Environment.NewLine;

            // Include any custom metadata entries (those not part of the standard set)
            var standardKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "Title", "Author", "Subject", "Keywords", "Creator", "Producer",
                "CreationDate", "ModDate", "Trapped"
            };

            // DocumentInfo implements IDictionary<string,string> via its indexer
            if (info is IDictionary<string, string> dict && dict.Count > 0)
            {
                foreach (var kvp in dict)
                {
                    if (!standardKeys.Contains(kvp.Key))
                    {
                        summary += $"  {kvp.Key}: {kvp.Value}{Environment.NewLine}";
                    }
                }
            }

            // Write the summary to a text file
            File.WriteAllText(summaryPath, summary);
        }

        Console.WriteLine($"Document information saved to '{summaryPath}'.");
    }
}
