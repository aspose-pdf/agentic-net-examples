// Add Custom XMP Metadata to PDF using PdfXmpMetadata
//
// Demonstrates loading a PDF, binding it to PdfXmpMetadata, registering a custom namespace, adding
// two XMP properties, and saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades; // PdfXmpMetadata resides here

class Program
{
    static void Main()
    {
        const string inputPath  = "DocumentA.pdf";
        const string outputPath = "DocumentA_TwoMeta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfXmpMetadata is part of the Facades API; no IDisposable needed
        var xmp = new PdfXmpMetadata();

        // Bind the existing PDF document
        xmp.BindPdf(inputPath);

        // Register a custom namespace (any URI can be used for the prefix)
        xmp.RegisterNamespaceURI("my", "http://example.com/ns/");

        // Add custom XMP metadata properties – the Add overload accepts plain strings
        xmp.Add("my:Author",   "John Doe");
        xmp.Add("my:Category", "Report");

        // Save the PDF with the new XMP metadata
        xmp.Save(outputPath);
        xmp.Close();

        Console.WriteLine($"PDF saved with XMP metadata to '{outputPath}'.");
    }
}
