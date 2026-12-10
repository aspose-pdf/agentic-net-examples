// Synchronize PDF CreationDate with XMP dc:date
//
// Demonstrates how to set the PDF document's Info.CreationDate and the XMP Dublin Core dc:date to
// the same value and save the file.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Define the target creation date
        DateTime targetDate = new DateTime(2021, 5, 20);

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Set the PDF document's Info creation date
            doc.Info.CreationDate = targetDate;

            // Register the Dublin Core namespace for XMP metadata
            doc.Metadata.RegisterNamespaceUri("dc", "http://purl.org/dc/elements/1.1/");

            // Set the XMP Dublin Core date (dc:date) to the same value.
            // XMP expects an ISO‑8601 string; we use UTC "Z" suffix for consistency.
            string isoDate = targetDate.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ");
            doc.Metadata["dc:date"] = new XmpValue(isoDate);

            // Save the updated PDF
            doc.Save("CreationDateSynced.pdf");
        }

        Console.WriteLine("PDF saved as 'CreationDateSynced.pdf' with synchronized creation dates.");
    }
}