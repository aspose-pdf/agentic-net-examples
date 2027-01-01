// Read and Update XMP Metadata in PDF
//
// Shows how to bind a PDF to the PdfXmpMetadata facade, read existing Dublin Core XMP values, add
// custom XMP properties with a new namespace, and save the updated PDF.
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
        const string inputPath = "NotesA.pdf";
        const string outputPath = "NotesA_Updated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF file to the XMP metadata handler (Facade API)
        using (PdfXmpMetadata xmp = new PdfXmpMetadata())
        {
            xmp.BindPdf(inputPath);

            // Retrieve existing standard Dublin Core properties using the proper API
            string title = GetXmpString(xmp, "dc:title");
            string creator = GetXmpString(xmp, "dc:creator");
            string description = GetXmpString(xmp, "dc:description");

            Console.WriteLine($"Existing XMP Title: {title}");
            Console.WriteLine($"Existing XMP Creator: {creator}");
            Console.WriteLine($"Existing XMP Description: {description}");

            // Define a custom namespace for new properties
            const string customPrefix = "custom";
            const string customNamespace = "http://example.com/custom/";

            // Register the custom namespace
            xmp.RegisterNamespaceURI(customPrefix, customNamespace);

            // Add two new custom properties (key format: "prefix:Name")
            xmp.Add($"{customPrefix}:Project", new XmpValue("Aspose PDF Integration"));
            xmp.Add($"{customPrefix}:ReviewedBy", new XmpValue("John Doe"));

            // Save the updated PDF (Facade API writes directly to the bound PDF)
            xmp.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }

    // Helper to read a string value from XMP metadata safely
    private static string GetXmpString(PdfXmpMetadata xmp, string key)
    {
        if (xmp.TryGetValue(key, out XmpValue value))
            return value.ToStringValue();
        return string.Empty;
    }
}
