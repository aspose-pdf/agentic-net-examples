// Set PDF Modification Date and Sync XMP Metadata
//
// Demonstrates how to set the PDF document's Info.ModDate and the corresponding XMP xmp:ModifyDate
// metadata, then save the updated file.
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
        const string outputPath = "ModDateSynced.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Set the document's Info.ModDate
            doc.Info.ModDate = new DateTime(2021, 6, 30);

            // Set the XMP ModifyDate to the same value using the native Metadata dictionary
            // The key for the XMP modify date is "xmp:ModifyDate" and the value should be an ISO‑8601 string.
            string isoDate = new DateTime(2021, 6, 30, 0, 0, 0, DateTimeKind.Utc)
                .ToString("yyyy-MM-ddTHH:mm:ssZ");
            doc.Metadata["xmp:ModifyDate"] = isoDate;

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved updated PDF to '{outputPath}'.");
    }
}
