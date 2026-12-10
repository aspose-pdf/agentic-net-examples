// Remove Dublin Core XMP Metadata from PDF
//
// Loads a PDF, binds its XMP metadata, removes specified Dublin Core properties, and saves the
// cleaned PDF document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "cleaned.pdf";

        // Verify that the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind XMP metadata to the source PDF
        var xmp = new PdfXmpMetadata();
        xmp.BindPdf(inputPath);

        // Register the Dublin Core namespace (prefix "dc")
        const string dcPrefix = "dc";
        const string dcUri    = "http://purl.org/dc/elements/1.1/";
        xmp.RegisterNamespaceURI(dcPrefix, dcUri);

        // Helper to safely remove a property if it exists
        void RemoveIfExists(string key)
        {
            if (xmp.Contains(key))
            {
                xmp.Remove(key);
                Console.WriteLine($"Removed XMP property: {key}");
            }
            else
            {
                Console.WriteLine($"Property not present, skipped: {key}");
            }
        }

        // Remove unwanted Dublin Core entries
        RemoveIfExists("dc:creator");
        RemoveIfExists("dc:description");

        // Save the PDF with the cleaned XMP metadata
        xmp.Save(outputPath);
        xmp.Close();

        Console.WriteLine($"Cleaned PDF saved to '{outputPath}'.");
    }
}
