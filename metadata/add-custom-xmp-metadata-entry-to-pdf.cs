// Add Custom XMP Metadata Entry to PDF
//
// Demonstrates how to register a custom XMP namespace, add a custom property (dept:code="FIN") to a
// PDF, and save the document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string outputPath = "DepartmentCodeMetadata.pdf";

        // Create a new PDF document and add a blank page
        using (Document doc = new Document())
        {
            doc.Pages.Add();

            // Register a custom XMP namespace with prefix "dept"
            string namespaceUri = "http://example.com/dept";
            doc.Metadata.RegisterNamespaceUri("dept", namespaceUri);

            // Add the custom XMP property dept:code="FIN"
            doc.Metadata["dept:code"] = "FIN";

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}