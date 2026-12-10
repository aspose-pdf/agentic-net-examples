// Combine PDF Author and XMP Creator Metadata
//
// Opens a PDF, extracts the standard Author property and the XMP dc:creator values, merges them
// into a distinct list, and writes the combined authors to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "CombinedAuthor.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(pdfPath))
            {
                var combined = new List<string>();

                // 1. Document.Info.Author
                if (!string.IsNullOrWhiteSpace(doc.Info.Author))
                    combined.Add(doc.Info.Author);

                // 2. XMP dc:creator values via Document.Metadata dictionary
                if (doc.Metadata != null && doc.Metadata.TryGetValue("dc:creator", out var creatorObj))
                {
                    foreach (var creator in ExtractStringValues(creatorObj))
                    {
                        if (!string.IsNullOrWhiteSpace(creator) && !combined.Contains(creator))
                            combined.Add(creator);
                    }
                }

                // Write each distinct author/creator on its own line
                File.WriteAllText(outputPath, string.Join(Environment.NewLine, combined));
                Console.WriteLine($"Combined author written to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    // Helper to normalise the various possible XMP value types to IEnumerable<string>
    private static IEnumerable<string> ExtractStringValues(object value)
    {
        if (value == null)
            return Enumerable.Empty<string>();

        switch (value)
        {
            case string s:
                return new[] { s };
            case string[] arr:
                return arr;
            case IEnumerable<string> strEnum:
                return strEnum;
            case IEnumerable<object> objEnum:
                return objEnum.OfType<string>();
            default:
                return Enumerable.Empty<string>();
        }
    }
}