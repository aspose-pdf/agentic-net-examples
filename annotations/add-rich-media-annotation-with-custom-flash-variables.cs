// Add Rich Media Annotation with Custom Flash Variables to PDF
//
// The example loads a PDF, creates a RichMediaAnnotation on page 3, sets custom Flash variables,
// optionally attaches RichMediaContent via reflection, updates the annotation, and saves the
// modified document.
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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 3 pages
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document does not contain page 3.");
                return;
            }

            // Get page 3 (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[3];

            // Define the annotation rectangle (llx, lly, urx, ury)
            Rectangle rect = new Rectangle(100, 500, 300, 600);

            // Instantiate the RichMediaAnnotation using the constructor that exists in all versions
            RichMediaAnnotation richMedia = new RichMediaAnnotation(page, rect);

            // Set custom Flash variables (key=value pairs separated by semicolons)
            richMedia.CustomFlashVariables = "var1=value1;var2=value2";

            // If the RichMediaContent type is present in the runtime assembly, create an instance
            // and assign it via reflection. This keeps the code compilable on versions where the type
            // does not exist.
            Type richMediaContentType = Type.GetType("Aspose.Pdf.Annotations.RichMediaContent, Aspose.Pdf");
            if (richMediaContentType != null)
            {
                object richMediaContent = Activator.CreateInstance(richMediaContentType);
                // Example: you could add a media file here if you have one:
                // var addFileMethod = richMediaContentType.GetMethod("AddFile", new[] { typeof(string) });
                // addFileMethod?.Invoke(richMediaContent, new object[] { "media.swf" });

                var contentProp = typeof(RichMediaAnnotation).GetProperty("RichMediaContent");
                contentProp?.SetValue(richMedia, richMediaContent);
            }

            // Apply the changes to the annotation
            richMedia.Update();

            // Add the annotation to the page's annotation collection
            page.Annotations.Add(richMedia);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"RichMediaAnnotation added and PDF saved to '{outputPath}'.");
    }
}
