// Add Multimedia Annotation and Export XFDF
//
// Demonstrates loading a PDF, inserting a screen (multimedia) annotation, exporting all annotations
// to XFDF via a MemoryStream, and saving the updated PDF.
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
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string mediaFilePath = "sample.mp4"; // path to multimedia file (audio/video)

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(mediaFilePath))
        {
            Console.Error.WriteLine($"Multimedia file not found: {mediaFilePath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Aspose.Pdf uses 1‑based page indexing. Get the first page.
            Page page = pdfDoc.Pages[1];

            // Define the rectangle where the annotation will appear (llx, lly, urx, ury).
            // Example: 100x100 points rectangle positioned at (100,500).
            Rectangle rect = new Rectangle(100, 500, 200, 600);

            // Add a multimedia (screen) annotation. For video use ScreenAnnotation; for audio use SoundAnnotation.
            ScreenAnnotation screen = new ScreenAnnotation(page, rect, mediaFilePath)
            {
                Title = "Sample Multimedia"
            };
            page.Annotations.Add(screen);

            // Export all annotations (including the multimedia one) to XFDF using a MemoryStream.
            using (MemoryStream xfdfStream = new MemoryStream())
            {
                // ExportAnnotationsToXfdf writes XFDF data to the provided stream.
                pdfDoc.ExportAnnotationsToXfdf(xfdfStream);
                // Reset position to read from the beginning.
                xfdfStream.Position = 0;
                string xfdfContent = Encoding.UTF8.GetString(xfdfStream.ToArray());
                Console.WriteLine("Exported XFDF content:");
                Console.WriteLine(xfdfContent);
            }

            // Save the modified PDF back to disk.
            pdfDoc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF with multimedia annotation saved to '{outputPdfPath}'.");
    }
}
