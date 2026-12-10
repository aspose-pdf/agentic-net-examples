// Add Custom XMP Metadata to PDF using PdfXmpMetadata
//
// Loads a PDF, binds it to PdfXmpMetadata, registers a custom namespace, adds three XMP metadata
// entries, retrieves them, and saves the updated PDF.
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
        const string inputPath = "CatalogB.pdf";
        const string outputPath = "CatalogB_Meta.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF to the XMP metadata handler
        var xmp = new PdfXmpMetadata();
        xmp.BindPdf(inputPath);

        // Register a custom namespace for our user‑defined properties
        const string customPrefix = "ex";
        const string customUri = "http://example.com/ns/";
        xmp.RegisterNamespaceURI(customPrefix, customUri);

        // Add three custom XMP metadata entries using the custom namespace
        xmp.Add($"{customPrefix}:Author", new XmpValue("John Doe"));
        xmp.Add($"{customPrefix}:Company", new XmpValue("Acme Corp"));
        xmp.Add($"{customPrefix}:Project", new XmpValue("Accessibility Demo"));

        // Retrieve and display the added metadata
        Console.WriteLine("Added XMP metadata:");
        if (xmp.TryGetValue($"{customPrefix}:Author", out XmpValue authorVal))
            Console.WriteLine($"Author: {authorVal.ToStringValue()}");
        if (xmp.TryGetValue($"{customPrefix}:Company", out XmpValue companyVal))
            Console.WriteLine($"Company: {companyVal.ToStringValue()}");
        if (xmp.TryGetValue($"{customPrefix}:Project", out XmpValue projectVal))
            Console.WriteLine($"Project: {projectVal.ToStringValue()}");

        // Save the PDF with the new XMP metadata
        xmp.Save(outputPath);
        xmp.Close();
        Console.WriteLine($"PDF saved with metadata to '{outputPath}'.");
    }
}
