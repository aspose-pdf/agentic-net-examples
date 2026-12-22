// Modify Text Annotation Opacity in PDF
//
// Demonstrates how to change the opacity of all Text annotations in a PDF to 0.4 using Aspose.Pdf's
// PdfContentEditor facade together with the Document API, and then save the result.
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

        // Bind the PDF with PdfContentEditor (facade API)
        PdfContentEditor editor = new PdfContentEditor();
        editor.BindPdf(inputPath);

        // Load the same PDF with Document to modify annotations
        using (Document doc = new Document(inputPath))
        {
            // Iterate through all pages (1‑based indexing)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Iterate all annotations on the page
                foreach (Annotation ann in page.Annotations)
                {
                    // Process only Text annotations
                    if (ann is TextAnnotation txtAnn)
                    {
                        // Set opacity to 0.4 (range 0.0‑1.0)
                        txtAnn.Opacity = 0.4f;
                    }
                }
            }

            // Overwrite the original file with the updated annotations
            doc.Save(inputPath);
        }

        // Save the edited PDF to the desired output using the facade
        editor.Save(outputPath);

        Console.WriteLine($"All Text annotations opacity set to 0.4 and saved to '{outputPath}'.");
    }
}