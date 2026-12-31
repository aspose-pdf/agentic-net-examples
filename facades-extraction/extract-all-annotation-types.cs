// Extract All Annotation Types from PDF
//
// Shows how to enumerate every annotation in a PDF, identify its type, optionally read its
// contents, and write the information to a text file using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "AllTypes.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load the PDF document using the high‑level Document API (PdfExtractor no longer supports annotation extraction)
        Document pdfDoc = new Document(pdfPath);

        // Get every possible AnnotationType value
        AnnotationType[] allTypes = (AnnotationType[])Enum.GetValues(typeof(AnnotationType));

        StringBuilder sb = new StringBuilder();

        foreach (Page page in pdfDoc.Pages)
        {
            foreach (Annotation annotation in page.Annotations)
            {
                // Ensure the annotation type is one of the values we are interested in (all of them in this case)
                if (Array.IndexOf(allTypes, annotation.AnnotationType) < 0)
                    continue;

                sb.AppendLine($"Page {page.Number}, Type: {annotation.AnnotationType}");

                // Try to obtain a textual representation of the annotation (most annotation classes expose a 'Contents' property)
                var contentsProp = annotation.GetType().GetProperty("Contents");
                if (contentsProp != null)
                {
                    var contents = contentsProp.GetValue(annotation) as string;
                    if (!string.IsNullOrEmpty(contents))
                        sb.AppendLine($"Contents: {contents}");
                }

                // Additional handling for well‑known annotation sub‑types (optional, but useful for richer output)
                switch (annotation)
                {
                    case TextAnnotation textAnn when !string.IsNullOrEmpty(textAnn.Contents):
                        sb.AppendLine($"Text: {textAnn.Contents}");
                        break;
                    case LinkAnnotation linkAnn when linkAnn.Action != null:
                        sb.AppendLine($"Link Action: {linkAnn.Action.GetType().Name}");
                        break;
                    // Add more cases here if you need specific data from other annotation types
                }

                sb.AppendLine();
            }
        }

        File.WriteAllText(outputPath, sb.ToString(), Encoding.UTF8);
        Console.WriteLine($"All annotations have been saved to '{outputPath}'.");
    }
}
