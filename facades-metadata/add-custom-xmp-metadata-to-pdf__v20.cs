// Add Custom XMP Metadata to a PDF
//
// Demonstrates how to bind XMP metadata to a PDF, register a custom namespace, add and retrieve
// custom properties, and save the updated document.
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
        const string inputPath = "ScheduleB.pdf";
        const string outputPath = "ScheduleB_Meta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind XMP metadata to the PDF
        using (var xmp = new PdfXmpMetadata())
        {
            xmp.BindPdf(inputPath);

            // Register a custom namespace prefix
            const string prefix = "ex";
            const string customNamespace = "http://example.com/custom/";
            xmp.RegisterNamespaceURI(prefix, customNamespace);

            // Prepare property keys
            string propOneKey = $"{prefix}:PropertyOne";
            string propTwoKey = $"{prefix}:PropertyTwo";

            // Remove existing entries if they exist (to avoid duplicates)
            if (xmp.Contains(propOneKey)) xmp.Remove(propOneKey);
            if (xmp.Contains(propTwoKey)) xmp.Remove(propTwoKey);

            // Add custom properties
            xmp.Add(propOneKey, new XmpValue("ValueOne"));
            xmp.Add(propTwoKey, new XmpValue("ValueTwo"));

            // Retrieve the added properties
            string propOne = null;
            string propTwo = null;

            if (xmp.TryGetValue(propOneKey, out XmpValue val1))
                propOne = val1.ToStringValue();

            if (xmp.TryGetValue(propTwoKey, out XmpValue val2))
                propTwo = val2.ToStringValue();

            Console.WriteLine($"PropertyOne: {propOne}");
            Console.WriteLine($"PropertyTwo: {propTwo}");

            // Save the PDF with the updated XMP metadata
            xmp.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF with metadata to '{outputPath}'.");
    }
}
