using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "ModDateSyncCurrent.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Current date/time for both the Info dictionary and the XMP metadata
            DateTime now = DateTime.Now;

            // Update the PDF's modification date in the Info dictionary
            doc.Info.ModDate = now;

            // Update the XMP metadata (xmp:ModifyDate) using the Metadata indexer
            if (doc.Metadata != null)
            {
                // XMP expects an ISO‑8601 string representation
                doc.Metadata["xmp:ModifyDate"] = now.ToString("o");
            }

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}
