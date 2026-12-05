using System;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string outputPath = "CustomNamespaceAdded.pdf";

        // Create a new PDF document with a single blank page
        using (Document doc = new Document())
        {
            doc.Pages.Add();

            // Register the custom namespace (prefix "myNs")
            doc.Metadata.RegisterNamespaceUri("myNs", "http://example.com/myNs");

            // Add the custom property myNs:category = "Report"
            doc.Metadata["myNs:category"] = "Report";

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}