// Extract and Export XMP Metadata from a PDF
//
// Demonstrates how to load a PDF, bind the XMP metadata handler, read specific XMP fields, and
// export the full XMP packet to an external file using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Facades; // for PdfXmpMetadata and XmpValue

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputMetadata = "metadata.xmp";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF document (deterministic disposal)
        using (Document pdfDoc = new Document(inputPdf))
        {
            // Bind XMP metadata handler to the loaded document
            PdfXmpMetadata xmp = new PdfXmpMetadata();
            // PdfXmpMetadata can bind directly from a file path or a stream
            xmp.BindPdf(inputPdf);

            // Retrieve specific XMP properties using TryGetValue
            string title = GetXmpString(xmp, "dc:title");
            string author = GetXmpString(xmp, "dc:creator");
            string creatorTool = GetXmpString(xmp, "xmp:CreatorTool");

            // Display retrieved values (optional)
            Console.WriteLine($"Title: {title}");
            Console.WriteLine($"Author: {author}");
            Console.WriteLine($"Creator Tool: {creatorTool}");

            // Export the full XMP packet to an external file
            byte[] packet = xmp.GetXmpMetadata();
            File.WriteAllBytes(outputMetadata, packet);

            // Clean up the XMP handler
            xmp.Close();
        }

        Console.WriteLine($"XMP metadata exported to '{outputMetadata}'.");
    }

    // Helper to safely read a string value from XMP metadata
    private static string GetXmpString(PdfXmpMetadata xmp, string propertyName)
    {
        if (xmp.TryGetValue(propertyName, out XmpValue value))
            return value.ToStringValue();
        return string.Empty;
    }
}
