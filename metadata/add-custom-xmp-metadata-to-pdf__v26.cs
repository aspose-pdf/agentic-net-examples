using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "ReviewStatusMetadata.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Define a custom XMP namespace (prefix and URI)
            const string nsPrefix = "myNs";
            const string nsUri = "http://example.com/myNs/";
            doc.Metadata.RegisterNamespaceUri(nsPrefix, nsUri);

            // Add the custom XMP property myNs:reviewStatus="Pending"
            doc.Metadata[$"{nsPrefix}:reviewStatus"] = "Pending";

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with custom XMP entry to '{outputPath}'.");
    }
}
