// Add Custom XMP Metadata Entry to PDF
//
// Demonstrates how to register a custom namespace and add a custom XMP metadata entry (proj:owner)
// to a PDF using Aspose.Pdf, then save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string outputPath = "OwnerMetadata.pdf";

        // Ensure the Document is disposed properly
        using (Document doc = new Document())
        {
            // Add a blank page so the PDF is not empty
            doc.Pages.Add();

            // Register a custom namespace with prefix "proj"
            doc.Metadata.RegisterNamespaceUri("proj", "http://example.com/proj");

            // Add the custom XMP entry proj:owner="John Doe"
            doc.Metadata["proj:owner"] = "John Doe";

            // Save the PDF file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with custom XMP entry to '{outputPath}'.");
    }
}
