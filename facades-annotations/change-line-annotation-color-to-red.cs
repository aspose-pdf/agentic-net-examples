// Change Line Annotation Color to Red
//
// Demonstrates locating a Line annotation in a PDF, setting its color to red, and saving the
// modified document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;      // LineAnnotation and base Annotation types
using Aspose.Pdf.Drawing;          // Point, Rectangle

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

        // Locate the first Line annotation: need its page number (1‑based) and index (0‑based)
        int targetPage  = -1;
        int targetIndex = -1;

        using (Document doc = new Document(inputPath))
        {
            // Pages are 1‑based in Aspose.Pdf
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];
                for (int j = 0; j < page.Annotations.Count; j++)
                {
                    if (page.Annotations[j] is LineAnnotation)
                    {
                        targetPage  = i;
                        targetIndex = j;   // zero‑based index within the page's Annotations collection
                        break;
                    }
                }
                if (targetPage != -1) break;
            }
        }

        if (targetPage == -1)
        {
            Console.WriteLine("No Line annotation found in the document.");
            return;
        }

        // Open the document again, modify the found annotation's colour and save.
        using (Document doc = new Document(inputPath))
        {
            // Retrieve the original line annotation
            LineAnnotation line = (LineAnnotation)doc.Pages[targetPage].Annotations[targetIndex];

            // Set the line colour to red
            line.Color = Aspose.Pdf.Color.Red;

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Line annotation colour changed to red and saved to '{outputPath}'.");
    }
}
