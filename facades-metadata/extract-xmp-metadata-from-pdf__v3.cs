// Extract XMP Metadata from PDF and Export to File
//
// Shows how to bind a PDF to PdfXmpMetadata, register a namespace, read specific XMP fields such as
// title and creator, and save the complete XMP packet to an external file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string metadataExportPath = "metadata.xmp";

        // Verify that the source PDF exists
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        // Create the XMP metadata facade and bind the PDF
        using (var xmp = new PdfXmpMetadata())
        {
            xmp.BindPdf(pdfPath);

            // Register the Dublin Core namespace (required for custom keys)
            const string dcPrefix = "dc";
            const string dcNamespace = "http://purl.org/dc/elements/1.1/";
            xmp.RegisterNamespaceURI(dcPrefix, dcNamespace);

            // Retrieve specific XMP fields using the registered namespace
            string title = string.Empty;
            string creator = string.Empty;

            if (xmp.TryGetValue($"{dcPrefix}:title", out var titleVal))
                title = titleVal.ToStringValue();

            if (xmp.TryGetValue($"{dcPrefix}:creator", out var creatorVal))
                creator = creatorVal.ToStringValue();

            Console.WriteLine($"XMP Title  : {title}");
            Console.WriteLine($"XMP Creator: {creator}");

            // Export the complete XMP metadata packet to an external file
            xmp.Save(metadataExportPath);
            Console.WriteLine($"XMP metadata exported to '{metadataExportPath}'.");
        }
    }
}
