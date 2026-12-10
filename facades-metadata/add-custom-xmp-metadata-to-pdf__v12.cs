// Add Custom XMP Metadata to PDF
//
// Shows how to load a PDF, register a custom XMP namespace, add a new XMP metadata property, and
// save the document with the updated metadata.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "DocumentH.pdf";
        const string outputPath = "DocumentH_Meta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document pdf = new Document(inputPath);

        // Register a custom namespace for the new XMP property
        pdf.Metadata.RegisterNamespaceUri("my", "http://example.com/my");

        // Add the custom XMP property (key is "prefix:Name")
        pdf.Metadata["my:CustomProperty"] = "SampleValue";

        // Save the PDF – the metadata is automatically written to the output file
        pdf.Save(outputPath);

        Console.WriteLine($"Metadata added and saved to '{outputPath}'.");
    }
}