// Update XMP Custom Status to Approved
//
// Shows how to register a custom XMP namespace, set a custom metadata entry (myNs:status) to
// "Approved", and save the modified PDF using Aspose.Pdf.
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
        const string outputPath = "StatusApproved.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Register the custom XMP namespace "myNs"
            const string nsPrefix = "myNs";
            const string nsUri = "http://example.com/myNs/"; // arbitrary URI for the custom namespace
            doc.Metadata.RegisterNamespaceUri(nsPrefix, nsUri);

            // Update (or add) the custom entry myNs:status to "Approved"
            doc.Metadata[$"{nsPrefix}:status"] = "Approved";

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"XMP entry updated and saved to '{outputPath}'.");
    }
}
