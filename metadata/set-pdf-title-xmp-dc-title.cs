// Set PDF Document Title and XMP dc:title Metadata
//
// Demonstrates how to assign a title to a PDF's Info dictionary and the corresponding XMP Dublin
// Core title using Aspose.Pdf, then save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Metadata), compile-tested before publishing.

using System;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string outputPath = "FinalReportMetadata.pdf";

        // Create a new PDF document and ensure deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page (required for a valid PDF)
            doc.Pages.Add();

            // Set the PDF document's Info title
            doc.Info.Title = "Final Report";

            // Register the Dublin Core namespace for XMP metadata
            doc.Metadata.RegisterNamespaceUri("dc", "http://purl.org/dc/elements/1.1/");

            // Set the XMP Dublin Core title (dc:title) to the same value
            doc.Metadata["dc:title"] = "Final Report";

            // Save the PDF with the updated metadata
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved as '{outputPath}' with title metadata.");
    }
}
