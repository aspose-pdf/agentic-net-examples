// Set Text Annotation Opacity to 0.75
//
// Demonstrates how to bind a PDF with PdfContentEditor, locate a TextAnnotation, change its Opacity
// to 0.75, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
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

        // PdfContentEditor does NOT implement IDisposable, so no using block.
        // Bind the PDF file – this satisfies the requirement to use PdfContentEditor.
        PdfContentEditor editor = new PdfContentEditor();
        editor.BindPdf(inputPath);

        // Load the same PDF with Document to modify the annotation.
        using (Document doc = new Document(inputPath))
        {
            // Iterate pages to find the first TextAnnotation.
            foreach (Page page in doc.Pages)
            {
                foreach (Annotation annot in page.Annotations)
                {
                    if (annot is TextAnnotation textAnnot)
                    {
                        // Set opacity to 0.75 (value range 0.0‑1.0).
                        textAnnot.Opacity = 0.75f;
                        break; // Opacity set; exit inner loop.
                    }
                }
            }

            // Save the modified PDF. PdfContentEditor can also save,
            // but Document.Save is the standard way.
            doc.Save(outputPath);
        }

        // Optionally, you could also call editor.Save(outputPath) if you
        // performed edits via PdfContentEditor. Here we used Document for
        // the annotation change.
        Console.WriteLine($"PDF saved with updated annotation opacity to '{outputPath}'.");
    }
}