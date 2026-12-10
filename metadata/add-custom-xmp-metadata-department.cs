// Add Custom XMP Metadata (Department) to PDF
//
// Demonstrates how to register a custom XMP namespace and add a custom property
// (myNs:department="Finance") to a PDF using Aspose.Pdf, then saves the document.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Create a new PDF document and add a blank page
        using (Document doc = new Document())
        {
            doc.Pages.Add();

            // Register a custom namespace (prefix -> URI) in the native XMP metadata
            const string nsPrefix = "myNs";
            const string nsUri = "http://example.com/myNs/";
            // Correct method name for registering a namespace in Document.Metadata
            doc.Metadata.RegisterNamespaceUri(nsPrefix, nsUri);

            // Add the custom XMP property myNs:department="Finance"
            doc.Metadata[nsPrefix + ":department"] = "Finance";

            // Save the PDF with the custom XMP entry
            doc.Save("CustomDeptMetadata.pdf");
        }

        Console.WriteLine("PDF saved as CustomDeptMetadata.pdf with custom XMP metadata.");
    }
}
