// Set Past CreationDate and Sync XMP dc:date
//
// Shows how to assign a past CreationDate to a PDF, synchronize it with the XMP dc:date metadata,
// verify the dates match, and save the updated document.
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
        const string outputPath = "PastDateSync.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Define a past creation date (UTC)
        DateTime pastDate = new DateTime(2000, 1, 1, 12, 0, 0, DateTimeKind.Utc);

        using (Document doc = new Document(inputPath))
        {
            // Set the PDF Info CreationDate
            doc.Info.CreationDate = pastDate;

            // Set XMP dc:date using an ISO‑8601 string (the Metadata dictionary accepts any object; a string is automatically wrapped as an XMP value)
            doc.Metadata["dc:date"] = pastDate.ToString("o");

            // Verify that the two dates match
            bool datesMatch = false;
            if (doc.Metadata.TryGetValue("dc:date", out var xmpObj))
            {
                // The stored value is a string; parse it back to DateTime
                if (DateTime.TryParse(xmpObj?.ToString(), out DateTime xmpDate))
                {
                    datesMatch = doc.Info.CreationDate == xmpDate;
                }
            }
            Console.WriteLine($"CreationDate and XMP dc:date synchronized: {datesMatch}");

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF with past CreationDate to '{outputPath}'.");
    }
}
