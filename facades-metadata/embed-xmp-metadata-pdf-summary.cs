// Embed XMP Metadata into a PDF and Create a Summary Report
//
// Demonstrates how to load a PDF, add custom and built‑in XMP metadata using the PdfXmpMetadata
// facade, save the updated PDF, enumerate all metadata entries, and write a textual summary report.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades; // PdfXmpMetadata lives here
using Aspose.Pdf.Facades; // for XmpValue

class Program
{
    static void Main()
    {
        // ---------------------------------------------------------------------
        // 1. Paths – adjust as needed
        // ---------------------------------------------------------------------
        const string inputPdfPath  = "input.pdf";
        const string outputPdfPath = "output_with_xmp.pdf";
        const string reportPath    = "xmp_summary.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // ---------------------------------------------------------------------
        // 2. Load the PDF and bind it to PdfXmpMetadata (Facade API)
        // ---------------------------------------------------------------------
        var xmp = new PdfXmpMetadata();
        xmp.BindPdf(inputPdfPath);

        // ---------------------------------------------------------------------
        // 3. Register a custom namespace (Dublin Core) and add custom properties
        // ---------------------------------------------------------------------
        const string dcPrefix = "dc";
        const string dcUri    = "http://purl.org/dc/elements/1.1/";
        xmp.RegisterNamespaceURI(dcPrefix, dcUri);

        // The Facade API accepts plain string values – no need for XmpValue objects.
        xmp.Add($"{dcPrefix}:title",       "Sample Document Title");
        xmp.Add($"{dcPrefix}:creator",     "John Doe");
        xmp.Add($"{dcPrefix}:description","This PDF contains sample XMP metadata.");
        xmp.Add($"{dcPrefix}:subject",    "Aspose.Pdf XMP Example");

        // ---------------------------------------------------------------------
        // 4. Add a built‑in property (CreateDate) using the DefaultMetadataProperties enum
        // ---------------------------------------------------------------------
        if (xmp.Contains(DefaultMetadataProperties.CreateDate))
            xmp.Remove(DefaultMetadataProperties.CreateDate);
        // Add the date as an ISO‑8601 string – the Facade API will store it correctly.
        xmp.Add(DefaultMetadataProperties.CreateDate, DateTime.UtcNow.ToString("o"));

        // ---------------------------------------------------------------------
        // 5. Save the PDF with the new XMP metadata
        // ---------------------------------------------------------------------
        xmp.Save(outputPdfPath);

        // ---------------------------------------------------------------------
        // 6. Enumerate all XMP entries (key/value pairs) BEFORE closing the facade
        // ---------------------------------------------------------------------
        var allProperties = new Dictionary<string, string>();
        foreach (string key in xmp.Keys)
        {
            if (xmp.TryGetValue(key, out XmpValue val))
                allProperties[key] = val.ToStringValue();
            else
                allProperties[key] = string.Empty;
        }

        // ---------------------------------------------------------------------
        // 7. Release resources
        // ---------------------------------------------------------------------
        xmp.Close();

        // ---------------------------------------------------------------------
        // 8. Write a summary report file
        // ---------------------------------------------------------------------
        using (var writer = new StreamWriter(reportPath, false))
        {
            writer.WriteLine("XMP Metadata Summary");
            writer.WriteLine("====================");
            writer.WriteLine($"Source PDF : {inputPdfPath}");
            writer.WriteLine($"Output PDF : {outputPdfPath}");
            writer.WriteLine($"Generated  : {DateTime.Now}");
            writer.WriteLine();
            writer.WriteLine("Embedded XMP Properties:");
            writer.WriteLine("-------------------------");

            foreach (var kvp in allProperties)
                writer.WriteLine($"{kvp.Key} = {kvp.Value}");
        }

        Console.WriteLine($"XMP metadata embedded and saved to '{outputPdfPath}'.");
        Console.WriteLine($"Summary report written to '{reportPath}'.");
    }
}
