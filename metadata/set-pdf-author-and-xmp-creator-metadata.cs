// Set PDF Author and XMP Creator Metadata
//
// Demonstrates how to set the standard PDF author information and the XMP Dublin Core creator
// property using Aspose.Pdf, then save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string outputPath = "BetaTestingMetadata.pdf";

        // Create a new PDF document and ensure deterministic disposal
        using (Document doc = new Document())
        {
            // Set the standard PDF author metadata
            doc.Info.Author = "Team Beta";

            // Register the Dublin Core namespace for XMP metadata
            doc.Metadata.RegisterNamespaceUri("dc", "http://purl.org/dc/elements/1.1/");

            // Set the XMP dc:creator property using an XmpValue instance
            var creator = new XmpValue("Team Beta");
            doc.Metadata["dc:creator"] = creator;

            // Save the PDF with the updated metadata
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with metadata to '{outputPath}'.");
    }
}
