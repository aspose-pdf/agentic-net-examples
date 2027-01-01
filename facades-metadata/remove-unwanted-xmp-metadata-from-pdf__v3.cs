// Remove XMP Metadata Entries from PDF
//
// Demonstrates how to load a PDF, bind its XMP metadata, remove built‑in and custom XMP properties,
// and save the updated document.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF and bind its XMP metadata
            using (PdfXmpMetadata xmp = new PdfXmpMetadata())
            {
                xmp.BindPdf(inputPath);

                // -----------------------------------------------------------------
                // Remove unwanted built‑in XMP properties (if they exist)
                // -----------------------------------------------------------------
                // Example: remove the standard "Creator" and "Producer" entries.
                // These are accessed via their string names, not via DefaultMetadataProperties.
                if (xmp.Contains("Creator"))
                    xmp.Remove("Creator");

                if (xmp.Contains("Producer"))
                    xmp.Remove("Producer");

                // -----------------------------------------------------------------
                // Remove custom XMP entries (if they exist)
                // -----------------------------------------------------------------
                // Register the namespaces that were used when the entries were added.
                const string dcNs  = "http://purl.org/dc/elements/1.1/";
                const string pdfNs = "http://ns.adobe.com/pdf/1.3/";
                xmp.RegisterNamespaceURI("dc", dcNs);
                xmp.RegisterNamespaceURI("pdf", pdfNs);

                // Custom keys are expressed as "prefix:propertyName".
                string creatorKey = "dc:creator";
                string producerKey = "pdf:Producer";

                if (xmp.Contains(creatorKey))
                    xmp.Remove(creatorKey);

                if (xmp.Contains(producerKey))
                    xmp.Remove(producerKey);

                // -----------------------------------------------------------------
                // XMP conformance validation – not available in the current API.
                // The PdfXmpMetadata class does not expose a validation method.
                // If validation is required, it must be performed via external tools
                // or by using the core Document API (Document.Validate()) which is
                // outside the scope of this example.
                // -----------------------------------------------------------------
                Console.WriteLine("XMP entries removed (if they existed). Validation not supported via PdfXmpMetadata.");

                // Save the updated PDF
                xmp.Save(outputPath);
            }

            Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
