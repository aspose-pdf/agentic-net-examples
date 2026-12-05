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
