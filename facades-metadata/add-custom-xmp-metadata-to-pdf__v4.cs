// Add Custom XMP Metadata to PDF
//
// Shows how to bind a PDF, register a custom XMP namespace, add custom XMP entries, and export the
// updated metadata to an external .xmp file using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputXmp = "metadata.xmp";

        // Verify that the source PDF exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Create the XMP metadata facade and bind the PDF
        using (PdfXmpMetadata xmp = new PdfXmpMetadata())
        {
            xmp.BindPdf(inputPdf);

            // Register a custom namespace (prefix -> URI)
            const string prefix = "MyCompany";
            const string uri = "http://example.com/mycompany";
            xmp.RegisterNamespaceURI(prefix, uri);

            // Add custom XMP entries using the registered namespace
            // XmpValue lives in the Aspose.Pdf namespace, so we reference it explicitly.
            xmp.Add($"{prefix}:Author", new Aspose.Pdf.XmpValue("John Doe"));
            xmp.Add($"{prefix}:Project", new Aspose.Pdf.XmpValue("Aspose Integration"));

            // Export the updated XMP metadata to an external file.
            xmp.Save(outputXmp);
            xmp.Close();
        }

        Console.WriteLine($"Custom XMP metadata saved to '{outputXmp}'.");
    }
}
