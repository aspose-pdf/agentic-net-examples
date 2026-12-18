// Export Figure Annotation to XFDF and Save PDF
//
// Loads a PDF, adds a square figure annotation, exports all annotations to XFDF using a
// MemoryStream, and saves the modified PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add a simple figure annotation (Square) on the first page
            Page page = doc.Pages[1]; // 1‑based indexing
            // Define the annotation rectangle (llx, lly, urx, ury)
            Rectangle rect = new Rectangle(100, 500, 300, 700);
            SquareAnnotation squareAnno = new SquareAnnotation(page, rect)
            {
                Color = Color.Red,
                InteriorColor = Color.FromRgb(1.0, 0.9, 0.9),
                Contents = "Sample figure annotation"
            };
            // Optional: set border width/style
            squareAnno.Border = new Border(squareAnno) { Width = 2, Style = BorderStyle.Solid };
            page.Annotations.Add(squareAnno);

            // Export all annotations (including the figure) to XFDF using a MemoryStream
            using (MemoryStream ms = new MemoryStream())
            {
                // ExportAnnotationsToXfdf writes XFDF content to the provided stream
                doc.ExportAnnotationsToXfdf(ms);

                // Retrieve the XFDF content as a string
                string xfdfContent = Encoding.UTF8.GetString(ms.ToArray());
                Console.WriteLine("XFDF export:");
                Console.WriteLine(xfdfContent);
            }

            // Save the modified PDF
            doc.Save(outputPath);
            Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
        }
    }
}
