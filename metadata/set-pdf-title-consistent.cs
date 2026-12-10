using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";          // source PDF
        const string outputPath = "ConsistentTitle.pdf"; // destination PDF
        const string title      = "Annual Summary";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPath}");
            return;
        }

        // Ensure deterministic disposal of the Document object
        using (Document doc = new Document(inputPath))
        {
            // Set the PDF document information title
            doc.Info.Title = title;

            // Set the XMP Dublin Core title (dc:title) to the same value using the Metadata dictionary
            doc.Metadata["dc:title"] = title;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with consistent title to '{outputPath}'.");
    }
}
