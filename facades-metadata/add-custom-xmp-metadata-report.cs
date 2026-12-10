// Add Custom XMP Metadata and Create a PDF Report
//
// Demonstrates how to bind a PDF to the XMP metadata facade, register a custom namespace, add a
// custom metadata entry, and export all metadata entries to a text report.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string reportPath = "DepartmentMetaReport.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF to the XMP metadata facade
        var xmp = new PdfXmpMetadata();
        xmp.BindPdf(inputPath);

        // Register a custom namespace and add a custom metadata entry
        const string prefix = "ex"; // any prefix you like
        const string uri = "http://example.com/custom/";
        xmp.RegisterNamespaceURI(prefix, uri);
        xmp.Add($"{prefix}:Department", new XmpValue("HR"));

        // Retrieve all metadata keys (including the custom one)
        var keys = xmp.Keys;

        using (var writer = new StreamWriter(reportPath, false))
        {
            writer.WriteLine("Custom PDF Metadata Report");
            writer.WriteLine("---------------------------");
            foreach (var key in keys)
            {
                if (xmp.TryGetValue(key, out XmpValue value))
                {
                    writer.WriteLine($"{key}: {value}");
                }
            }
        }

        xmp.Close();

        Console.WriteLine($"Metadata report saved to '{reportPath}'.");
    }
}
