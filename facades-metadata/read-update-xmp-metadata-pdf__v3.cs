// Read and Update XMP Metadata in a PDF
//
// Shows how to bind a PDF to the PdfXmpMetadata facade, read existing XMP values, add custom
// namespace properties, and save the updated PDF.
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
        const string inputPath = "NotesA.pdf";
        const string outputPath = "NotesA_Updated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            using (PdfXmpMetadata xmp = new PdfXmpMetadata())
            {
                // Bind the PDF file to the XMP metadata facade
                xmp.BindPdf(inputPath);

                // Helper to read a property safely (returns "(not set)" if missing)
                string Read(string key)
                {
                    return xmp.TryGetValue(key, out XmpValue val) ? val.ToStringValue() : "(not set)";
                }

                // Retrieve existing XMP metadata values
                string title    = Read("dc:title");
                string creator  = Read("dc:creator");
                string producer = Read("pdf:Producer");

                Console.WriteLine($"Existing XMP - Title: {title}");
                Console.WriteLine($"Existing XMP - Creator: {creator}");
                Console.WriteLine($"Existing XMP - Producer: {producer}");

                // Register a custom namespace (if not already registered)
                xmp.RegisterNamespaceURI("my", "http://example.com/ns/");

                // Add or replace two custom XMP properties
                const string prop1 = "my:CustomProperty1";
                const string prop2 = "my:CustomProperty2";

                if (xmp.Contains(prop1))
                    xmp.Remove(prop1);
                xmp.Add(prop1, new XmpValue("Custom Value 1"));

                if (xmp.Contains(prop2))
                    xmp.Remove(prop2);
                xmp.Add(prop2, new XmpValue("Custom Value 2"));

                // Save the updated PDF with the modified XMP packet
                xmp.Save(outputPath);
            }

            Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
