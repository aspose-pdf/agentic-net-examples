using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "SubjectDeptLaw.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Set the PDF document's Subject metadata
            doc.Info.Subject = "Legal";

            // Register a custom XMP namespace with prefix "dept"
            doc.Metadata.RegisterNamespaceUri("dept", "http://example.com/dept/");
            // Add the custom XMP property dept:code = "LAW"
            doc.Metadata["xmp:dept:code"] = "LAW";

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved to {outputPath}");
    }
}
