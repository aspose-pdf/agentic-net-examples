// Load PDF with Dynamic XFA Form and Save Unchanged
//
// Demonstrates loading a PDF that contains a dynamic XFA form using Aspose.Pdf and saving it
// without any modifications.
//
// Aspose.PDF for .NET 26.11.0 example (Forms), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "loaded_xfa.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF containing a dynamic XFA form.
        // Aspose.Pdf preserves the XFA content automatically.
        using (Document doc = new Document(inputPath))
        {
            // Save the document unchanged.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved as '{outputPath}'.");
    }
}