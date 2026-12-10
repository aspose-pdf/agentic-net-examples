// Remove Hyperlink Annotation Borders on Page 8
//
// Demonstrates how to load a PDF, locate hyperlink (LinkAnnotation) annotations on the eighth page,
// set their border width to zero to hide the visible border, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify the document has at least 8 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 8)
            {
                Console.Error.WriteLine("Document contains fewer than 8 pages.");
                return;
            }

            // Get page eight
            Page pageEight = doc.Pages[8];

            // Iterate over all annotations on page eight
            foreach (Annotation annot in pageEight.Annotations)
            {
                // Hyperlink annotations are represented by LinkAnnotation
                if (annot is LinkAnnotation)
                {
                    // Remove the visible border by setting its width to zero
                    annot.Border.Width = 0;
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}