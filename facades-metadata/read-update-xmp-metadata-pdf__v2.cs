// Read and Update XMP Metadata in a PDF
//
// Shows how to bind a PDF with the XMP metadata facade, read an existing XMP property, add a new
// custom property, and save the updated PDF using Aspose.Pdf.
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
        const string inputPath  = "MinutesB.pdf";
        const string outputPath = "MinutesB_Updated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Bind the PDF with the XMP metadata facade
        using (PdfXmpMetadata xmp = new PdfXmpMetadata())
        {
            xmp.BindPdf(inputPath);

            // -----------------------------------------------------------------
            // 1. Read an existing XMP property (e.g., dc:title)
            // -----------------------------------------------------------------
            // The Dublin Core namespace (dc) is built‑in, so we can address the
            // property directly with the "dc:title" key.
            if (xmp.TryGetValue("dc:title", out XmpValue titleValue))
            {
                Console.WriteLine($"Existing title: {titleValue.ToStringValue()}");
            }
            else
            {
                Console.WriteLine("Existing title: (none)");
            }

            // -----------------------------------------------------------------
            // 2. Add a new custom property
            // -----------------------------------------------------------------
            // Register a custom namespace (optional – Dublin Core is already known).
            // Here we reuse the Dublin Core namespace for demonstration.
            // If you prefer a custom namespace, uncomment the RegisterNamespaceURI line
            // and use the corresponding prefix in the key.
            // xmp.RegisterNamespaceURI("ex", "http://example.com/ns/1.0/");

            // Add the property. The key must be in the form "prefix:propertyName".
            // Using the dc prefix for simplicity.
            const string customKey = "dc:description";
            // Remove the property first if it already exists to avoid duplicate errors.
            if (xmp.Contains(customKey))
            {
                xmp.Remove(customKey);
            }
            xmp.Add(customKey, new XmpValue("Updated minutes with additional notes."));

            // -----------------------------------------------------------------
            // 3. Save the updated PDF
            // -----------------------------------------------------------------
            xmp.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}
