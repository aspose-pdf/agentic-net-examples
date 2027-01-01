// Add Custom XMP Metadata to PDF using Aspose.Pdf.Facades
//
// Demonstrates how to bind a PDF with Aspose.Pdf.Facades, register a custom XMP namespace, add and
// retrieve a custom XMP property, and save the updated document.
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
        const string inputPath = "ProposalA.pdf";
        const string outputPath = "ProposalA_Meta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize the XMP metadata handler
        using (PdfXmpMetadata xmp = new PdfXmpMetadata())
        {
            // Load the existing PDF into the handler
            xmp.BindPdf(inputPath);

            // Define a custom namespace URI for the new property
            string customNamespace = "http://example.com/ns/";
            string prefix = "ex"; // any prefix you like
            string propertyName = "CustomProperty";
            string propertyValue = "Added via Aspose.Pdf.Facades";

            // Register the custom namespace
            xmp.RegisterNamespaceURI(prefix, customNamespace);

            // Add the new XMP property (key must be "prefix:Name")
            string qualifiedKey = $"{prefix}:{propertyName}";
            xmp.Add(qualifiedKey, new XmpValue(propertyValue));

            // Retrieve the property to confirm it was added
            if (xmp.TryGetValue(qualifiedKey, out XmpValue retrieved))
            {
                Console.WriteLine($"Retrieved XMP property: {propertyName} = {retrieved.ToStringValue()}");
            }
            else
            {
                Console.WriteLine($"Failed to retrieve XMP property: {qualifiedKey}");
            }

            // Save the PDF with the updated metadata
            xmp.Save(outputPath);
            Console.WriteLine($"PDF saved with metadata: {outputPath}");
        }
    }
}
