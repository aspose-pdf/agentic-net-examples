// Update PDF Creation Date and Sync XMP dc:date
//
// Loads a PDF, sets the document's Info.CreationDate to the current date/time, synchronizes the XMP
// Dublin Core dc:date metadata, and saves the updated file as DateSyncCurrent.pdf.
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
        const string outputPath = "DateSyncCurrent.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document
            using (Document doc = new Document(inputPath))
            {
                // Current date/time
                DateTime now = DateTime.Now;

                // Update the creation date in the document's Info dictionary
                doc.Info.CreationDate = now;

                // Sync the XMP Dublin Core date (dc:date) with the same value
                const string dcPrefix = "dc";
                const string dcUri = "http://purl.org/dc/elements/1.1/";
                // Register the Dublin Core namespace
                doc.Metadata.RegisterNamespaceUri(dcPrefix, dcUri);
                // Set the date using the indexer (ISO 8601 format)
                doc.Metadata[$"{dcPrefix}:date"] = now.ToString("o");

                // Save the updated PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF saved with updated dates: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
