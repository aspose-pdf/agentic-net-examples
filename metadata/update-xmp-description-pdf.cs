// Update XMP Description in PDF using Aspose.Pdf
//
// Shows how to register the Dublin Core namespace, modify the dc:description XMP field via
// XmpValue, and save the updated PDF.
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
        const string outputPath = "XmpDescriptionUpdated.pdf";
        const string newDescription = "Updated description via XMP.";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Register the Dublin Core namespace (required for dc: properties)
                doc.Metadata.RegisterNamespaceUri("dc", "http://purl.org/dc/elements/1.1/");

                // Modify the Dublin Core description field using the metadata indexer
                doc.Metadata["dc:description"] = new XmpValue(newDescription);

                // Save the updated PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"XMP description updated and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
