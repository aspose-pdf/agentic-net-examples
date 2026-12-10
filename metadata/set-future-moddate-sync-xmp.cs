// Set Future Modification Date and Sync XMP in PDF
//
// Demonstrates how to assign a future modification date to a PDF, update the corresponding XMP
// xmp:ModifyDate property, verify the sync, and save the result.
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
        const string outputPath = "FutureModSync.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Define a future modification date (UTC)
        DateTime futureDate = DateTime.UtcNow.AddDays(30);

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Set the document's Info.ModDate
            doc.Info.ModDate = futureDate;

            // Set the XMP xmp:ModifyDate property using ISO‑8601 format via the native Metadata dictionary
            string isoDate = futureDate.ToString("yyyy-MM-ddTHH:mm:ssZ");
            doc.Metadata["xmp:ModifyDate"] = new XmpValue(isoDate);

            // Verify that the XMP property matches the future date
            if (doc.Metadata.TryGetValue("xmp:ModifyDate", out XmpValue storedValue) &&
                storedValue?.ToStringValue() == isoDate)
            {
                Console.WriteLine("XMP ModifyDate successfully set to future date.");
            }
            else
            {
                Console.Error.WriteLine("XMP ModifyDate does not match the expected value.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF with future ModDate to '{outputPath}'.");
    }
}
