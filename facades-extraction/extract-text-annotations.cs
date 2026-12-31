// Extract Text Annotations from PDF to Text File
//
// Shows how to load a PDF with Aspose.Pdf, iterate through each page, collect only Text (sticky
// note) annotations, and save their contents to a plain‑text file.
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
        const string inputPath = "input.pdf";
        const string outputPath = "TextOnly.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document pdfDocument = new Document(inputPath);

        // Collect text from only Text annotations (sticky notes)
        StringBuilder sb = new StringBuilder();
        foreach (Page page in pdfDocument.Pages)
        {
            foreach (Annotation annotation in page.Annotations)
            {
                // Text annotations are represented by the TextAnnotation class
                if (annotation is TextAnnotation textAnnotation)
                {
                    // The Contents property holds the user‑entered text
                    if (!string.IsNullOrEmpty(textAnnotation.Contents))
                    {
                        sb.AppendLine(textAnnotation.Contents);
                    }
                }
            }
        }

        // Save the extracted annotation text to a file
        File.WriteAllText(outputPath, sb.ToString());
        Console.WriteLine($"Text annotations saved to '{outputPath}'.");
    }
}
