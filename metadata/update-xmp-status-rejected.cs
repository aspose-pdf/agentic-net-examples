using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "StatusRejected.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Register the custom XMP namespace (replace URI with the actual one if known)
            doc.Metadata.RegisterNamespaceUri("myNs", "http://example.com/myNs/");

            // Update the custom XMP entry myNs:status to "Rejected"
            doc.Metadata["myNs:status"] = "Rejected";

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated XMP saved to '{outputPath}'.");
    }
}
