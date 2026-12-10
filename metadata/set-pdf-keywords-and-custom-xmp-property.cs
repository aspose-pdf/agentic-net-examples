// Set PDF Keywords and Custom XMP Property
//
// Demonstrates how to assign standard PDF keywords and add a custom XMP property (dept:code) to a
// PDF using Aspose.Pdf, then save the modified document.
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
        const string outputPath = "KeywordsDeptCon.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Set the standard PDF Info Keywords property
            doc.Info.Keywords = "legal, contract";

            // Add custom XMP namespace and property using the native Metadata dictionary
            const string deptPrefix = "dept";
            const string deptNamespace = "http://example.com/dept/";

            // Register the namespace (XMP uses an xmlns entry for the prefix)
            doc.Metadata[$"xmlns:{deptPrefix}"] = deptNamespace;

            // Set the custom XMP property dept:code = "CON"
            doc.Metadata[$"{deptPrefix}:code"] = "CON";

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved as '{outputPath}'.");
    }
}
