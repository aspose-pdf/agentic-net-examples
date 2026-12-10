// Synchronize XMP ModifyDate with PDF ModDate
//
// Shows how to copy the PDF's Info.ModDate into the XMP xmp:ModifyDate field and save the updated
// document.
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
        const string outputPath = "SyncModDateMetadata.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the PDF has a ModDate; if not, set it to now
            if (doc.Info.ModDate == DateTime.MinValue)
                doc.Info.ModDate = DateTime.UtcNow;

            // Synchronize XMP xmp:ModifyDate with the PDF's Info.ModDate
            // The native XMP metadata is exposed via the Document.Metadata dictionary.
            // The key for the modify date is "xmp:ModifyDate" and the value must be an ISO‑8601 string.
            string isoDate = doc.Info.ModDate.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ");
            doc.Metadata["xmp:ModifyDate"] = isoDate;

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with synchronized ModifyDate: {outputPath}");
    }
}
