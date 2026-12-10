// Add Custom XMP Metadata to PDF and Retrieve It
//
// Demonstrates how to bind XMP metadata to a PDF, register a custom namespace, add and retrieve
// custom XMP properties, and save the updated document.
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
        const string inputPath = "ScheduleA.pdf";
        const string outputPath = "ScheduleA_Meta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create an XMP metadata handler and bind it to the document
            PdfXmpMetadata xmp = new PdfXmpMetadata();
            xmp.BindPdf(doc);

            // Register a custom namespace (prefix, URI)
            xmp.RegisterNamespaceURI("my", "http://example.com/my");

            // Add two custom XMP properties under the registered namespace
            // Remove existing entries first to avoid duplicates
            if (xmp.Contains("my:Property1")) xmp.Remove("my:Property1");
            if (xmp.Contains("my:Property2")) xmp.Remove("my:Property2");

            xmp.Add("my:Property1", new XmpValue("Value1"));
            xmp.Add("my:Property2", new XmpValue("Value2"));

            // Retrieve the properties to verify they were stored correctly
            string prop1 = xmp.TryGetValue("my:Property1", out XmpValue val1) ? val1.ToStringValue() : "<not found>";
            string prop2 = xmp.TryGetValue("my:Property2", out XmpValue val2) ? val2.ToStringValue() : "<not found>";

            Console.WriteLine($"Property1 = {prop1}");
            Console.WriteLine($"Property2 = {prop2}");

            // Save the modified PDF with the new XMP metadata
            doc.Save(outputPath);

            // Close the XMP handler (optional, but good practice)
            xmp.Close();
        }

        Console.WriteLine($"PDF with XMP metadata saved to '{outputPath}'.");
    }
}
