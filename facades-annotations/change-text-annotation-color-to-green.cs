// Recolor Text Annotation to Green with PdfContentEditor
//
// Demonstrates how to use PdfContentEditor together with the core Document API to change the color
// of a specific TextAnnotation to green and save the updated PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const int annotationIndex = 0; // zero‑based index of the text annotation to modify

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF with PdfContentEditor (facade API)
        using (PdfContentEditor editor = new PdfContentEditor())
        {
            editor.BindPdf(inputPath);

            // Modify the annotation color using the core Document API
            using (Document doc = new Document(inputPath))
            {
                // Ensure the page and annotation exist
                if (doc.Pages.Count == 0 || doc.Pages[1].Annotations.Count <= annotationIndex)
                {
                    Console.Error.WriteLine("Specified annotation not found.");
                    return;
                }

                // Cast to TextAnnotation (the type we want to recolor)
                if (doc.Pages[1].Annotations[annotationIndex] is TextAnnotation textAnno)
                {
                    // Set the annotation border/color to green
                    textAnno.Color = Aspose.Pdf.Color.Green;
                }

                // Save the modified document to a temporary file
                string tempPath = Path.GetTempFileName();
                doc.Save(tempPath);

                // Re‑bind the editor to the updated file before final save
                editor.BindPdf(tempPath);
            }

            // Save the final PDF using the facade
            editor.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}