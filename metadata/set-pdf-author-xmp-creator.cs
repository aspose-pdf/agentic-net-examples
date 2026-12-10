// Set PDF Author and XMP Creator Metadata
//
// Demonstrates how to assign the document's Info.Author and the XMP dc:creator property using
// Aspose.Pdf, then save the updated PDF as UnifiedAuthor.pdf.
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
        const string outputPath = "UnifiedAuthor.pdf";
        const string author = "Team Alpha";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Set PDF document author (Info dictionary)
            doc.Info.Author = author;

            // Register the Dublin Core namespace for XMP metadata
            doc.Metadata.RegisterNamespaceUri("dc", "http://purl.org/dc/elements/1.1/");

            // Set XMP dc:creator property (array of creators)
            doc.Metadata["dc:creator"] = new[] { author };

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF with unified author to '{outputPath}'.");
    }
}
