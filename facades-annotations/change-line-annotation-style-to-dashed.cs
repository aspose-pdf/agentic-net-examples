// Change Line Annotation Border to Dashed
//
// Loads a PDF, finds the first Line annotation, sets its border style to a dashed pattern, and
// saves the modified document.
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

        // Load the PDF and locate the first Line annotation.
        using (Document doc = new Document(inputPath))
        {
            LineAnnotation lineAnno = null;

            for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
            {
                var annotations = doc.Pages[pageNum].Annotations;
                foreach (var annot in annotations)
                {
                    if (annot is LineAnnotation la)
                    {
                        lineAnno = la;
                        break;
                    }
                }
                if (lineAnno != null) break;
            }

            if (lineAnno == null)
            {
                Console.WriteLine("No Line annotation found. Saving original PDF.");
                doc.Save(outputPath);
                return;
            }

            // Change the line style to a dashed pattern by setting the border style.
            if (lineAnno.Border != null)
            {
                lineAnno.Border.Style = BorderStyle.Dashed;
            }
            else
            {
                lineAnno.Border = new Border(lineAnno) { Style = BorderStyle.Dashed };
            }

            // Save the updated PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Line annotation style updated and saved to '{outputPath}'.");
    }
}
