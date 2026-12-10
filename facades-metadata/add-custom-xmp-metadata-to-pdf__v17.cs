// Add Custom XMP Metadata to PDF
//
// Shows how to bind a PDF with PdfXmpMetadata, register a custom XMP namespace, add and retrieve a
// custom property, and save the updated PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades; // PdfXmpMetadata lives here

class Program
{
    static void Main()
    {
        const string inputPath = "ProposalA.pdf";
        const string outputPath = "ProposalA_Meta.pdf"; // corrected output name

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Custom XMP namespace and property
        const string nsUri = "http://example.com/ns/";
        const string prefix = "ex"; // any short prefix you like
        const string propName = "ProposalID";
        const string propValue = "12345";

        // Bind XMP metadata, add property, retrieve it, and save
        using (PdfXmpMetadata xmp = new PdfXmpMetadata())
        {
            // Load the PDF into the XMP metadata handler
            xmp.BindPdf(inputPath);

            // Register the custom namespace (prefix -> URI)
            xmp.RegisterNamespaceURI(prefix, nsUri);

            // Add a new custom XMP property. The key must be "prefix:Name"
            string qualifiedName = $"{prefix}:{propName}";
            // Use XmpValue overload for the value
            xmp.Add(qualifiedName, new XmpValue(propValue));

            // Retrieve the property to verify it was added
            if (xmp.TryGetValue(qualifiedName, out XmpValue retrievedValue))
            {
                Console.WriteLine($"Retrieved XMP property '{propName}': {retrievedValue.ToStringValue()}");
            }
            else
            {
                Console.WriteLine($"Failed to retrieve XMP property '{propName}'.");
            }

            // Save the PDF with the updated metadata
            xmp.Save(outputPath);
        }

        Console.WriteLine($"PDF with metadata saved to '{outputPath}'.");
    }
}
