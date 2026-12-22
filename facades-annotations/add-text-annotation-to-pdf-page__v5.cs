// Add Text Annotation to a PDF Page
//
// Demonstrates loading a PDF, creating a TextAnnotation (sticky‑note) on page 2, and saving the
// modified document using Aspose.Pdf.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF using the high‑level Document API (PdfContentEditor does not expose AddTextAnnotation)
        Document pdf = new Document(inputPath);

        // Define rectangle coordinates for the annotation (lower‑left X/Y, upper‑right X/Y)
        double llx = 100; // lower‑left X
        double lly = 500; // lower‑left Y
        double urx = 200; // upper‑right X
        double ury = 550; // upper‑right Y

        // Create a TextAnnotation (a sticky‑note style comment)
        TextAnnotation txtAnnot = new TextAnnotation(pdf.Pages[2], new Rectangle(llx, lly, urx, ury))
        {
            Title = "Comment",
            Contents = "Comment"
        };

        // Add the annotation to page 2
        pdf.Pages[2].Annotations.Add(txtAnnot);

        // Save the modified PDF
        pdf.Save(outputPath);

        Console.WriteLine($"Annotation added and saved to '{outputPath}'.");
    }
}
