// Add Custom XMP Metadata to PDF and Export
//
// Demonstrates how to register a custom XMP namespace, add a custom property to a PDF's metadata,
// save the changes, and export the updated XMP packet to an external file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputMetadataPath = "output.xmp";

        // Custom XMP entry details
        const string customNamespace = "http://example.com/custom/";
        const string customPrefix = "cust";
        const string customPropertyName = "MyProperty";
        const string customPropertyValue = "MyValue";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        // Load the PDF document
        Document doc = new Document(pdfPath);

        // Register the custom namespace and add the custom property using the Document.Metadata API
        doc.Metadata.RegisterNamespaceUri(customPrefix, customNamespace);
        doc.Metadata[$"{customPrefix}:{customPropertyName}"] = customPropertyValue;

        // Save the PDF (overwrites the original – change the path if a new file is desired)
        doc.Save(pdfPath);

        // Export the updated XMP packet to an external file
        using (MemoryStream ms = new MemoryStream())
        {
            doc.GetXmpMetadata(ms);
            File.WriteAllBytes(outputMetadataPath, ms.ToArray());
        }

        Console.WriteLine($"Updated XMP metadata exported to '{outputMetadataPath}'.");
    }
}
