// Add Custom XMP Metadata to PDF and Save
//
// Shows how to bind a PDF to the XMP metadata handler, register a custom namespace, add and
// retrieve a custom XMP property, and save the PDF with the new metadata.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "ProposalB.pdf";
        const string outputPath = "ProposalB_Meta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Create an instance of the XMP metadata handler
        using (PdfXmpMetadata xmp = new PdfXmpMetadata())
        {
            // Bind the existing PDF to the XMP handler
            xmp.BindPdf(inputPath);

            // Define a custom namespace URI (must be a valid URI) and a prefix
            const string customNamespace = "http://example.com/customns/";
            const string prefix = "ex"; // any short prefix you like

            // Register the custom namespace
            xmp.RegisterNamespaceURI(prefix, customNamespace);

            // Add a new custom XMP property using the "prefix:name" key syntax
            string propertyKey = $"{prefix}:ProjectID";
            xmp.Add(propertyKey, new XmpValue("12345"));

            // Retrieve the property to verify it was added
            string retrievedValue = null;
            if (xmp.TryGetValue(propertyKey, out XmpValue value))
            {
                retrievedValue = value.ToStringValue();
            }
            Console.WriteLine($"Retrieved XMP property 'ProjectID': {retrievedValue}");

            // Save the PDF with the updated XMP metadata
            xmp.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with metadata as '{outputPath}'.");
    }
}
