// Set PDF Keywords and Add Custom XMP Property
//
// Shows how to assign standard PDF Info keywords, register a custom XMP namespace, add a custom XMP
// property, and save the PDF using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string outputPath = "DraftMetadata.pdf";

        // Create a new PDF document and ensure deterministic disposal
        using (Document doc = new Document())
        {
            // Set the standard PDF Info keywords
            doc.Info.Keywords = "draft, internal";

            // Define custom XMP namespace
            const string myNsPrefix = "myNs";
            const string myNsUri = "http://example.com/myNs";

            // Register the custom namespace with the XMP metadata system
            doc.Metadata.RegisterNamespaceUri(myNsPrefix, myNsUri);

            // Add the custom XMP property myNs:status = "Draft"
            doc.Metadata[$"{myNsPrefix}:status"] = new XmpValue("Draft");

            // Save the PDF with the updated metadata
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
