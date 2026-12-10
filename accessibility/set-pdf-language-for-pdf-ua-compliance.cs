// Set PDF Language for PDF/UA Compliance
//
// Demonstrates loading a tagged PDF, setting its document language to English to satisfy PDF/UA
// accessibility requirements, and saving the updated file.
//
// Aspose.PDF for .NET 26.11.0 example (Accessibility), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the tagged content interface
            ITaggedContent tagged = doc.TaggedContent;

            // Set the document language to English (PDF/UA requirement)
            tagged.SetLanguage("en-US");

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Tagged PDF saved with language set to English: {outputPath}");
    }
}