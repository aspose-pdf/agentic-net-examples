// Add Custom XMP Metadata to PDF
//
// Shows how to bind a PDF, register a custom XMP namespace, add a new metadata property, and save
// the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Paths for input and output PDFs
        string inputPdf = "DocumentE.pdf";
        string outputPdf = "DocumentE_Meta.pdf";

        // Define a custom namespace prefix and its URI
        string prefix = "myNS";
        string uri = "http://example.com/myNS";

        // Verify that the source PDF exists
        if (!File.Exists(inputPdf))
        {
            Console.WriteLine($"Input file '{inputPdf}' not found.");
            return;
        }

        // Bind the PDF, register the namespace, add a property, and save
        using (PdfXmpMetadata xmp = new PdfXmpMetadata())
        {
            xmp.BindPdf(inputPdf);
            xmp.RegisterNamespaceURI(prefix, uri);
            xmp.Add($"{prefix}:PropertyName", "value");
            xmp.Save(outputPdf);
        }

        Console.WriteLine($"Metadata added and saved to '{outputPdf}'.");
    }
}