using System;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string outputPath = "DeadlineMetadata.pdf";

        // Use Document directly and manage XMP via its Metadata property
        using (Document doc = new Document())
        {
            // Ensure the PDF has at least one page
            doc.Pages.Add();

            // Register the custom namespace with prefix "proj"
            doc.Metadata.RegisterNamespaceUri("proj", "http://example.com/proj/");

            // Add the custom XMP property "proj:deadline"
            doc.Metadata["proj:deadline"] = "2024-12-31";

            // Save the PDF – XMP metadata is persisted automatically
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with custom XMP entry to '{outputPath}'.");
    }
}
