// Add Custom XMP Metadata to PDF and List All Properties
//
// Demonstrates how to bind a PDF to Aspose.Pdf.Facades.PdfXmpMetadata, register a custom namespace,
// add or update XMP entries, enumerate all metadata properties, and save the updated PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_with_xmp.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF to the XMP metadata handler
        var xmp = new PdfXmpMetadata();
        xmp.BindPdf(inputPath);

        // Custom namespace for our entries
        const string customNs = "http://example.com/customns/";
        const string prefix = "ex"; // any prefix you like

        // Register the custom namespace
        xmp.RegisterNamespaceURI(prefix, customNs);

        // Add / update custom XMP properties (key format: "prefix:Name")
        xmp.Add($"{prefix}:Author", new XmpValue("John Doe"));
        xmp.Add($"{prefix}:Project", new XmpValue("Aspose PDF Demo"));
        // If a property may already exist, remove it before re‑adding
        if (xmp.Contains($"{prefix}:Version"))
            xmp.Remove($"{prefix}:Version");
        xmp.Add($"{prefix}:Version", new XmpValue("1.0"));

        // Enumerate all XMP properties
        Console.WriteLine("XMP Metadata properties:");
        foreach (string key in xmp.Keys)
        {
            if (xmp.TryGetValue(key, out XmpValue value))
            {
                Console.WriteLine($"{key} = {value.ToStringValue()}");
            }
        }

        // Save the PDF with the updated metadata
        xmp.Save(outputPath);
        xmp.Close();

        Console.WriteLine($"PDF saved with XMP metadata to '{outputPath}'.");
    }
}
