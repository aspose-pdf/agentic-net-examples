// Set Identical Creation and Modification Dates in PDF
//
// Demonstrates how to assign the same timestamp to the CreationDate and ModDate metadata of a PDF
// document using Aspose.Pdf and save the result.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Define the timestamp as a local time (Aspose.Pdf requires local DateTime for metadata)
        DateTime timestamp = new DateTime(2023, 1, 1, 12, 0, 0, DateTimeKind.Local);

        // Create a new PDF document and ensure proper disposal
        using (Document doc = new Document())
        {
            // Add a blank page (optional, ensures the PDF is not empty)
            doc.Pages.Add();

            // Set CreationDate and ModDate to the identical local timestamp
            doc.Info.CreationDate = timestamp;
            doc.Info.ModDate = timestamp;

            // Save the PDF with the specified name
            doc.Save("IdenticalDates.pdf");
        }
    }
}