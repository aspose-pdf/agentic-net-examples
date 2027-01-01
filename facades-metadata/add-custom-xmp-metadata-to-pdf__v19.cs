// Add Custom XMP Metadata to PDF using PdfXmpMetadata
//
// Demonstrates how to bind an existing PDF, register a custom namespace, add and retrieve XMP
// metadata properties, and save the updated document.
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
        const string inputPath = "ScheduleA.pdf";
        const string outputPath = "ScheduleA_Meta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Create the XMP metadata handler (Facades API)
            using (PdfXmpMetadata xmp = new PdfXmpMetadata())
            {
                // Bind the existing PDF file to the XMP handler
                xmp.BindPdf(inputPath);

                // Register a custom namespace for our properties
                const string prefix = "ex";
                const string uri = "http://example.com/ns/custom";
                xmp.RegisterNamespaceURI(prefix, uri);

                // Add two custom XMP properties using the registered namespace
                xmp.Add($"{prefix}:CustomProperty1", new XmpValue("Value of property 1"));
                xmp.Add($"{prefix}:CustomProperty2", new XmpValue("Value of property 2"));

                // Retrieve the properties to verify they were set
                string prop1 = null, prop2 = null;
                if (xmp.TryGetValue($"{prefix}:CustomProperty1", out XmpValue val1))
                    prop1 = val1.ToStringValue();
                if (xmp.TryGetValue($"{prefix}:CustomProperty2", out XmpValue val2))
                    prop2 = val2.ToStringValue();

                Console.WriteLine($"Retrieved Property1: {prop1}");
                Console.WriteLine($"Retrieved Property2: {prop2}");

                // Save the PDF with the new XMP metadata
                xmp.Save(outputPath);
                Console.WriteLine($"PDF with metadata saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
