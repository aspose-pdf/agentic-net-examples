// Update XMP Creator Metadata in PDF
//
// Shows how to register the Dublin Core namespace, set the dc:creator XMP field, and save the PDF
// using Aspose.PDF.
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
        const string outputPath = "XmpCreatorUpdated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Register the Dublin Core namespace (dc) if it hasn't been registered yet
            doc.Metadata.RegisterNamespaceUri("dc", "http://purl.org/dc/elements/1.1/");

            // Set the dc:creator property. The Metadata indexer works with the full
            // qualified name (prefix:property). A simple string value is sufficient –
            // Aspose.PDF will store it as an XMP sequence internally.
            doc.Metadata["dc:creator"] = "John Doe";

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"XMP creator updated and saved to '{outputPath}'.");
    }
}
