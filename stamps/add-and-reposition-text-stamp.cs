// Add and Reposition a Text Stamp on a PDF Page
//
// The example loads a PDF, adds a TextStamp to page 10, saves a temporary file, then reopens it to
// locate the stamp annotation and move it to specific coordinates before saving the final document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string tempPath = "temp_stamped.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // ------------------------------------------------------------
        // 1. Load the PDF, add a TextStamp to page 10, set its height, and
        //    save a temporary file.
        // ------------------------------------------------------------
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 10 pages (1‑based indexing).
            if (doc.Pages.Count < 10)
            {
                Console.Error.WriteLine("The document contains fewer than 10 pages.");
                return;
            }

            // Create a text stamp and configure its appearance.
            TextStamp stamp = new TextStamp("Sample Stamp");
            stamp.Height = 50; // points
            stamp.HorizontalAlignment = HorizontalAlignment.Center;
            stamp.VerticalAlignment = VerticalAlignment.Top;

            // Add the stamp to page 10.
            doc.Pages[10].AddStamp(stamp);

            // Save the intermediate PDF.
            doc.Save(tempPath);
        }

        // ------------------------------------------------------------
        // 2. Re‑open the temporary PDF, locate the stamp annotation on page 10,
        //    move it to the desired coordinates, and save the final PDF.
        // ------------------------------------------------------------
        using (Document doc = new Document(tempPath))
        {
            // Guard against a missing page.
            if (doc.Pages.Count < 10)
            {
                Console.Error.WriteLine("The temporary document contains fewer than 10 pages.");
                return;
            }

            Page page = doc.Pages[10];
            StampAnnotation stampAnno = null;

            // Find the first StampAnnotation that was created by AddStamp.
            foreach (Annotation annot in page.Annotations)
            {
                if (annot is StampAnnotation sa)
                {
                    stampAnno = sa;
                    break;
                }
            }

            if (stampAnno == null)
            {
                Console.Error.WriteLine("No stamp annotation found on page 10.");
                return;
            }

            // Desired new lower‑left corner (xIndent, yIndent).
            double xIndent = 100;
            double yIndent = 200;

            // Preserve the original width and height of the stamp.
            double width = stampAnno.Rect.URX - stampAnno.Rect.LLX;
            double height = stampAnno.Rect.URY - stampAnno.Rect.LLY;

            // Update the rectangle to the new position.
            stampAnno.Rect = new Aspose.Pdf.Rectangle(
                xIndent,
                yIndent,
                xIndent + width,
                yIndent + height);

            // Save the final PDF.
            doc.Save(outputPath);
        }
    }
}
