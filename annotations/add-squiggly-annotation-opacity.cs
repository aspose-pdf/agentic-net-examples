// Add Squiggly Annotation with Opacity to PDF
//
// Loads an existing PDF, creates a yellow squiggly annotation with 70% opacity on the first page,
// and saves the result as a new PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "SquigglyAgreement.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Use the first page; adjust index as needed
            Page page = doc.Pages[1];

            // Define the annotation rectangle (lower‑left x, lower‑left y, upper‑right x, upper‑right y)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Create the squiggly annotation
            SquigglyAnnotation squiggly = new SquigglyAnnotation(page, rect)
            {
                Title = "Review",
                Contents = "Please review this section.",
                Opacity = 0.7f,
                // Use Aspose.Pdf.Color for the annotation color to avoid ambiguity with System.Drawing.Color
                Color = Aspose.Pdf.Color.Yellow
            };

            // Add the annotation to the page
            page.Annotations.Add(squiggly);

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Annotated PDF saved to '{outputPath}'.");
    }
}
