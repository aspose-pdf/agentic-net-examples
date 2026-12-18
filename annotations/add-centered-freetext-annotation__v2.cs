// Add Center-Aligned FreeText Annotation to PDF
//
// Shows how to create a FreeText annotation with centered text, configure its appearance, add it to
// a page, and save the updated PDF using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // Needed for DefaultAppearance (System.Drawing.Color)
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text;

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
            // Access the first page (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[1];

            // Define the annotation rectangle (lower‑left x/y, upper‑right x/y)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Build the required DefaultAppearance (font name, size, colour)
            // DefaultAppearance expects System.Drawing.Color, so we keep the System.Drawing namespace here.
            DefaultAppearance appearance = new DefaultAppearance("Helvetica", 12, System.Drawing.Color.Black);

            // Create a FreeTextAnnotation on the page with the appearance
            FreeTextAnnotation freeText = new FreeTextAnnotation(page, rect, appearance)
            {
                Contents = "Sample free text",
                // Center‑align the text inside the annotation
                Justification = Justification.Center,
                // Set a light‑gray background colour (Aspose.Pdf.Color is required)
                Color = Aspose.Pdf.Color.LightGray
            };

            // Add the annotation to the page's annotation collection
            page.Annotations.Add(freeText);

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"FreeTextAnnotation added and saved to '{outputPath}'.");
    }
}
