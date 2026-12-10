// Set PDF Author and XMP Creator Metadata
//
// Demonstrates how to set the PDF document's Info.Author property and the XMP dc:creator metadata
// field, then save the file.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string outputPath = "ConsistentAuthor.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page (required for a valid PDF)
            doc.Pages.Add();

            // Set the PDF Info author property
            doc.Info.Author = "Bob Smith";

            // Register the Dublin Core namespace and set the dc:creator XMP property
            doc.Metadata.RegisterNamespaceUri("dc", "http://purl.org/dc/elements/1.1/");
            doc.Metadata["dc:creator"] = "Bob S.";

            // Save the document as PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
