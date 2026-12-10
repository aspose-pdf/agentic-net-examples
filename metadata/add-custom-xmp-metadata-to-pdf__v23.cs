// Add Custom XMP Metadata to PDF
//
// Shows how to register a custom namespace and add XMP metadata entries (proj:id, proj:phase,
// proj:owner) to a PDF document using Aspose.Pdf, then save the updated file.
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
        const string outputPath = "ProjectCustomMetadata.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Define a custom namespace for project metadata
            const string projPrefix = "proj";
            const string projUri = "http://example.com/proj";

            // Register the custom namespace with the XMP metadata
            doc.Metadata.RegisterNamespaceUri(projPrefix, projUri);

            // Add custom XMP properties under the project namespace
            doc.Metadata[$"{projPrefix}:id"] = "12345";
            doc.Metadata[$"{projPrefix}:phase"] = "Design";
            doc.Metadata[$"{projPrefix}:owner"] = "John Doe";

            // Save the PDF (PDF format is the default for Document.Save)
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with custom XMP metadata to '{outputPath}'.");
    }
}
