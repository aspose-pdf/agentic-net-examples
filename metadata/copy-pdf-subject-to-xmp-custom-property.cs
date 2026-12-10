// Copy PDF Subject to XMP Custom Property
//
// Demonstrates how to read the Subject from a PDF's Info dictionary, store it as a custom XMP
// metadata entry (dept:description), and save the updated document.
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
        const string outputPath = "SubjectToDeptDesc.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Retrieve the Subject from the document's Info dictionary
            string subject = doc.Info.Subject ?? string.Empty;

            // Store the Subject value into a custom XMP entry "dept:description"
            // The core API exposes XMP metadata through the Document.Metadata dictionary.
            // Adding a key with a namespace prefix automatically creates a custom property.
            doc.Metadata["dept:description"] = subject;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with XMP custom entry to '{outputPath}'.");
    }
}
