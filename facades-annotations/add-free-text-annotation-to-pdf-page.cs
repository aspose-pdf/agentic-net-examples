// Add Free Text Annotation to PDF
//
// Shows how to load a PDF, create a free‑text annotation with a custom appearance, place it on the
// first page, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;               // for System.Drawing.Color
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text;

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

        try
        {
            // Load the PDF using the high‑level Document API.
            Document doc = new Document(inputPath);

            // Define the rectangle for the free‑text annotation (lower‑left X/Y, upper‑right X/Y).
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 600, 300, 650);

            // Create a DefaultAppearance that defines font, size and colour for the annotation text.
            // NOTE: The constructor expects System.Drawing.Color, not Aspose.Pdf.Color.
            var appearance = new DefaultAppearance("Helvetica", 12, System.Drawing.Color.Black);

            // Create the FreeTextAnnotation and set its properties.
            var freeText = new FreeTextAnnotation(doc.Pages[1], rect, appearance)
            {
                Contents = "Sample free text annotation",
                // Set the border colour of the annotation using Aspose.Pdf.Color.
                Color = Aspose.Pdf.Color.Yellow
            };

            // Add the annotation to page 1.
            doc.Pages[1].Annotations.Add(freeText);

            // Save the modified PDF.
            doc.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
