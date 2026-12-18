// Export PDF Annotations to XFDF and Delete Annotation
//
// Loads a PDF, adds a text annotation, exports all annotations to XFDF via a MemoryStream, then
// removes the added annotation and saves the updated PDF.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Add a text annotation to the first page
            Page page = doc.Pages[1];
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);
            TextAnnotation txtAnn = new TextAnnotation(page, rect)
            {
                Title    = "Note",
                Contents = "This is a sample text annotation.",
                Open     = true,
                Icon     = TextIcon.Note
            };
            page.Annotations.Add(txtAnn);

            // Export all annotations (including the one just added) to XFDF via a MemoryStream
            using (MemoryStream xfdfStream = new MemoryStream())
            {
                // Use the core API ExportAnnotationsToXfdf – no XfdfSaveOptions class exists.
                doc.ExportAnnotationsToXfdf(xfdfStream);

                // For demonstration, reset the stream position and output the XFDF as text
                xfdfStream.Position = 0;
                using (StreamReader reader = new StreamReader(xfdfStream))
                {
                    string xfdfContent = reader.ReadToEnd();
                    Console.WriteLine("Exported XFDF:");
                    Console.WriteLine(xfdfContent);
                }
            }

            // Delete the previously added annotation
            page.Annotations.Delete(txtAnn);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}
