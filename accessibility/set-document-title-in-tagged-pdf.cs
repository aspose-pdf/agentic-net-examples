// Set PDF Document Title for Accessibility
//
// Loads a tagged PDF, sets its document title to improve accessibility, and saves the updated file.
//
// Aspose.PDF for .NET 26.12.0 example (Accessibility), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Tagged;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPath))
        {
            // Access the tagged content interface.
            ITaggedContent tagged = doc.TaggedContent;

            // Set the document title for accessibility purposes.
            tagged.SetTitle("Accessibility Example");

            // Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved updated PDF to '{outputPath}'.");
    }
}