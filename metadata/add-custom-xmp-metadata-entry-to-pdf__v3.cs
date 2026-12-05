using System;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string outputPath = "ApprovalDateMetadata.pdf";

        // Create a new PDF document and ensure deterministic disposal
        using (Document doc = new Document())
        {
            // Register the custom XMP namespace (prefix "myNs")
            doc.Metadata.RegisterNamespaceUri("myNs", "http://example.com/myNs");

            // Add the custom XMP property myNs:approvalDate="2023-08-15"
            doc.Metadata["myNs:approvalDate"] = "2023-08-15";

            // Save the PDF with the custom XMP entry
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with custom XMP metadata to '{outputPath}'.");
    }
}