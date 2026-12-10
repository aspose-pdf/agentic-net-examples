// Extract PDF Title from Info Dictionary and XMP Metadata
//
// The example opens a PDF, reads the document title from the Info dictionary and the XMP dc:title
// metadata, then writes both values to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "CombinedTitle.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        using (Document doc = new Document(pdfPath))
        {
            // DocumentInfo.Title (Info dictionary)
            string infoTitle = doc.Info.Title ?? string.Empty;

            // XMP dc:title via the native Metadata dictionary (core API)
            string xmpTitle = string.Empty;
            if (doc.Metadata != null && doc.Metadata.ContainsKey("dc:title"))
            {
                // The value is an XmpValue instance; calling ToString() yields its string representation.
                var raw = doc.Metadata["dc:title"];
                xmpTitle = raw?.ToString() ?? string.Empty;
            }

            string combined = $"Info.Title: {infoTitle}{Environment.NewLine}XMP dc:title: {xmpTitle}";
            File.WriteAllText(outputPath, combined);
        }

        Console.WriteLine($"Titles written to {outputPath}");
    }
}
