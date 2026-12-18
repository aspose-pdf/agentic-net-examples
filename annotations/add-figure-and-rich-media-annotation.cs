// Add Figure and Multimedia Annotations to PDF Page
//
// Demonstrates loading a PDF, placing a stamp (figure) annotation with an image, adding a
// file‑attachment (multimedia) annotation on page 9, and saving the updated document.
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
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string figureImagePath = "figure.jpg";      // image for the figure annotation
        const string multimediaFilePath = "sample.mp4";   // multimedia file for the annotation

        // Verify required files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(figureImagePath))
        {
            Console.Error.WriteLine($"Figure image not found: {figureImagePath}");
            return;
        }
        if (!File.Exists(multimediaFilePath))
        {
            Console.Error.WriteLine($"Multimedia file not found: {multimediaFilePath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the document has at least 9 pages
            if (doc.Pages.Count < 9)
            {
                Console.Error.WriteLine("The document does not contain page 9.");
                return;
            }

            // Get page 9 (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[9];

            // ---------- Figure Annotation (implemented as StampAnnotation) ----------
            // Define the rectangle where the figure will appear (llx, lly, urx, ury)
            Aspose.Pdf.Rectangle figureRect = new Aspose.Pdf.Rectangle(100, 500, 300, 700);

            // Load the image into a MemoryStream – StampAnnotation.Image expects a Stream
            MemoryStream imgStream = new MemoryStream(File.ReadAllBytes(figureImagePath));

            // Create a stamp annotation that can hold an image
            StampAnnotation figureAnn = new StampAnnotation(page, figureRect)
            {
                Title = "Sample figure annotation",
                Image = imgStream // assign the stream directly
            };

            // Add the figure annotation to the page
            page.Annotations.Add(figureAnn);

            // ---------- Multimedia Annotation (implemented as FileAttachmentAnnotation) ----------
            // Define the rectangle for the multimedia annotation
            Aspose.Pdf.Rectangle mediaRect = new Aspose.Pdf.Rectangle(320, 500, 520, 700);

            // Create a file‑attachment annotation that points to the multimedia file
            FileSpecification fileSpec = new FileSpecification(multimediaFilePath);
            FileAttachmentAnnotation mediaAnn = new FileAttachmentAnnotation(page, mediaRect, fileSpec)
            {
                Title = "Sample multimedia annotation"
            };

            // Add the multimedia annotation to the page
            page.Annotations.Add(mediaAnn);

            // Save the modified PDF
            doc.Save(outputPdfPath);

            // Close the image stream after saving (the annotation holds a reference to it)
            imgStream.Dispose();
        }

        Console.WriteLine($"PDF saved with annotations to '{outputPdfPath}'.");
    }
}
