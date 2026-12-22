// Change Dash Pattern of Line Annotation
//
// Shows how to modify a line annotation's border dash pattern to a 5‑2 sequence using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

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

        // Load the PDF with the high‑level Document API (PdfContentEditor does not expose annotation helpers directly)
        Document doc = new Document(inputPath);

        // Iterate through all pages and their annotations
        foreach (Page page in doc.Pages)
        {
            for (int i = 0; i < page.Annotations.Count; i++)
            {
                Annotation annotation = page.Annotations[i];

                // Process only Line annotations
                if (annotation is LineAnnotation lineAnn)
                {
                    // Ensure a Border object exists
                    if (lineAnn.Border == null)
                        lineAnn.Border = new Border(lineAnn);

                    // Change dash pattern to 5‑2 (array of dash lengths)
                    // Dash has a constructor that accepts the dash array directly.
                    lineAnn.Border.Dash = new Dash(new int[] { 5, 2 });
                }
            }
        }

        // Save the modified PDF
        doc.Save(outputPath);
        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
