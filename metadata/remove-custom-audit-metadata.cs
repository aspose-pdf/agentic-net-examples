// Remove Custom Audit Metadata from PDF
//
// Demonstrates how to delete a custom XMP metadata property (audit:reviewed) from a PDF by
// overwriting it with an empty value and saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "AuditMetadataRemoved.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document
            using (Document doc = new Document(inputPath))
            {
                // Register the custom namespace (replace the URI with the real one if known)
                doc.Metadata.RegisterNamespaceUri("audit", "http://example.com/audit");

                // Overwrite the custom XMP property "audit:reviewed" with an empty value
                doc.Metadata["audit:reviewed"] = string.Empty;

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Metadata removed and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
