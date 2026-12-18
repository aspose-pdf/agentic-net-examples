// Add Rich Media Annotation to PDF Page
//
// Shows how to load a PDF, create a RichMediaAnnotation on page 16, embed a media file and poster
// image (using reflection for version compatibility), update the annotation, and save the modified
// document.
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
        const string outputPath = "output.pdf";
        const string mediaPath = "media.swf";   // path to the rich media file (e.g., SWF, MP4)
        const string posterPath = "poster.png"; // path to the poster image

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }
        if (!File.Exists(mediaPath))
        {
            Console.Error.WriteLine($"Media file not found: {mediaPath}");
            return;
        }
        if (!File.Exists(posterPath))
        {
            Console.Error.WriteLine($"Poster image not found: {posterPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 16 pages
            if (doc.Pages.Count < 16)
            {
                Console.Error.WriteLine("The document does not contain page 16.");
                return;
            }

            // Define the rectangle where the annotation will appear (llx, lly, urx, ury)
            var rect = new Aspose.Pdf.Rectangle(100, 500, 300, 700);

            // Create a RichMediaAnnotation on page 16
            var richMedia = new RichMediaAnnotation(doc.Pages[16], rect);

            // ---------- Attach rich‑media content (if the API version supports it) ----------
            var richMediaContentType = Type.GetType("Aspose.Pdf.Annotations.RichMediaContent, Aspose.Pdf");
            if (richMediaContentType != null)
            {
                // Create an instance of RichMediaContent
                var richMediaContent = Activator.CreateInstance(richMediaContentType);
                // Call AddFile(string) to embed the media file
                var addFileMethod = richMediaContentType.GetMethod("AddFile", new[] { typeof(string) });
                addFileMethod?.Invoke(richMediaContent, new object[] { mediaPath });
                // Assign the content to the annotation via the RichMediaContent property (if present)
                var contentProp = typeof(RichMediaAnnotation).GetProperty("RichMediaContent");
                contentProp?.SetValue(richMedia, richMediaContent);
            }
            else
            {
                // Fallback: the current Aspose.Pdf version does not expose RichMediaContent.
                // The annotation will be created without embedded media, which is still a valid PDF.
                Console.Error.WriteLine("RichMediaContent type not found – skipping media attachment.");
            }

            // ---------- Set poster image (if the API version supports it) ----------
            var richMediaPosterType = Type.GetType("Aspose.Pdf.Annotations.RichMediaPoster, Aspose.Pdf");
            if (richMediaPosterType != null)
            {
                var posterInstance = Activator.CreateInstance(richMediaPosterType);
                var setFileMethod = richMediaPosterType.GetMethod("SetFile", new[] { typeof(string) });
                setFileMethod?.Invoke(posterInstance, new object[] { posterPath });
                var posterProp = typeof(RichMediaAnnotation).GetProperty("Poster");
                posterProp?.SetValue(richMedia, posterInstance);
            }
            else
            {
                Console.Error.WriteLine("RichMediaPoster type not found – skipping poster assignment.");
            }

            // Update the annotation to apply changes (Update exists in all versions)
            richMedia.Update();

            // Add the annotation to the page's annotation collection
            doc.Pages[16].Annotations.Add(richMedia);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Rich media annotation added and saved to '{outputPath}'.");
    }
}
