// Extract FreeText Annotations to Text File
//
// Loads a PDF, iterates through all pages to collect the contents of FreeText annotations, and
// writes the collected text to a .txt file.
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
        const string inputPdf = "input.pdf";
        const string outputTxt = "FreeText.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF document.
        Document pdfDocument = new Document(inputPdf);

        StringBuilder freeTextContents = new StringBuilder();

        // Iterate through all pages and collect FreeText annotation contents.
        foreach (Page page in pdfDocument.Pages)
        {
            foreach (Annotation annotation in page.Annotations)
            {
                if (annotation is FreeTextAnnotation freeText && !string.IsNullOrEmpty(freeText.Contents))
                {
                    freeTextContents.AppendLine(freeText.Contents);
                }
            }
        }

        // Write the collected FreeText annotation contents to the output file.
        File.WriteAllText(outputTxt, freeTextContents.ToString());

        Console.WriteLine($"FreeText annotation contents saved to '{outputTxt}'.");
    }
}
