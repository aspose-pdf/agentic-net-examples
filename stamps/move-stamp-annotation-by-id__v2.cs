// Move a Stamp Annotation on a Specific Page
//
// The example loads a PDF, locates a stamp annotation with a given name on page 11, moves it to new
// coordinates while preserving its size, and saves the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";
        const string stampId    = "stampK"; // the Name assigned to the stamp when it was created
        const double newX = 1100;
        const double newY = 1100;

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 11 pages (1‑based indexing)
            if (doc.Pages.Count < 11)
            {
                Console.Error.WriteLine("Document does not contain page 11.");
                return;
            }

            // Get page 11
            Page page = doc.Pages[11];

            // Find the stamp annotation with the specified Name (Id property does not exist)
            StampAnnotation targetStamp = null;
            foreach (Annotation annot in page.Annotations)
            {
                if (annot is StampAnnotation stamp && stamp.Name == stampId)
                {
                    targetStamp = stamp;
                    break;
                }
            }

            if (targetStamp == null)
            {
                Console.Error.WriteLine($"Stamp with Name '{stampId}' not found on page 11.");
                return;
            }

            // Preserve the original size of the stamp
            Aspose.Pdf.Rectangle oldRect = targetStamp.Rect;
            double width  = oldRect.URX - oldRect.LLX;
            double height = oldRect.URY - oldRect.LLY;

            // Move the stamp to the new coordinates (lower‑left corner at newX,newY)
            targetStamp.Rect = new Aspose.Pdf.Rectangle(newX, newY, newX + width, newY + height);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Stamp moved and saved to '{outputPath}'.");
    }
}
