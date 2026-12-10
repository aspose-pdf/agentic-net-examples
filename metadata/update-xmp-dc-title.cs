// Update XMP dc:title Metadata in PDF
//
// Shows how to modify the XMP dc:title field of a PDF using Aspose.Pdf's metadata API and save the
// updated document.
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
        const string outputPath = "XmpTitleUpdated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Register the Dublin Core namespace (dc) if it is not already present
            doc.Metadata.RegisterNamespaceUri("dc", "http://purl.org/dc/elements/1.1/");

            // Set the dc:title property using the core Metadata API (no XmpValue type needed)
            doc.Metadata.Add("dc:title", "Updated Document Title");

            // Save the modified PDF – XMP metadata is automatically persisted
            doc.Save(outputPath);
        }

        Console.WriteLine($"XMP title updated and saved to '{outputPath}'.");
    }
}
