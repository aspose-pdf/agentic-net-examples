// Synchronize XMP dc:date with PDF Creation Date
//
// Demonstrates reading a PDF's creation date, ensuring it exists, formatting it as ISO‑8601,
// updating the XMP Dublin Core dc:date property, and saving the modified document.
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
        const string outputPath = "SyncDateMetadata.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has a creation date; if missing, set it to now (UTC)
            if (doc.Info.CreationDate == DateTime.MinValue)
                doc.Info.CreationDate = DateTime.UtcNow;

            // Format the creation date as an ISO‑8601 UTC string
            string isoDate = doc.Info.CreationDate.ToUniversalTime()
                                 .ToString("yyyy-MM-ddTHH:mm:ssZ");

            // Sync the Dublin Core dc:date property with the document's creation date.
            // The core API stores XMP metadata in the Document.Metadata dictionary.
            // Using the "dc:date" key automatically registers the Dublin Core namespace.
            doc.Metadata["dc:date"] = isoDate;

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with synchronized XMP dc:date: {outputPath}");
    }
}
