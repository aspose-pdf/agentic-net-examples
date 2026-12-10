// Set PDF Title and XMP dc:title Metadata
//
// Demonstrates how to set the PDF document's Info.Title property and the XMP Dublin Core dc:title
// metadata, then save the file.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string outputPath = "BetaReleaseMetadata.pdf";

        // Create a new PDF document (or load an existing one)
        using (Document doc = new Document())
        {
            // Set the PDF document's Info.Title property
            doc.Info.Title = "Beta Release";

            // Register the Dublin Core (dc) namespace required for XMP properties
            doc.Metadata.RegisterNamespaceUri("dc", "http://purl.org/dc/elements/1.1/");

            // Set the XMP dc:title metadata using an XmpValue instance
            var xmpTitle = new Aspose.Pdf.XmpValue("Beta Release");
            doc.Metadata["dc:title"] = xmpTitle;

            // Save the PDF with the updated metadata
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
