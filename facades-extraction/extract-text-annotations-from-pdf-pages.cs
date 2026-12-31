// Extract Text Annotations from PDF Pages to a Text File
//
// Loads a PDF, iterates pages 3 through 7, collects the contents of all Text annotations, and
// writes each note to a separate line in a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "TextNotes.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        try
        {
            // Load the PDF document
            Document doc = new Document(pdfPath);

            // Define the page range (3 through 7, inclusive)
            int startPage = 3;
            int endPage   = 7;
            int maxPage   = doc.Pages.Count;
            endPage = Math.Min(endPage, maxPage);

            // Collect the contents of all Text annotations in the range
            List<string> notes = new List<string>();
            for (int pageNum = startPage; pageNum <= endPage; pageNum++)
            {
                Page page = doc.Pages[pageNum];
                foreach (Annotation annotation in page.Annotations)
                {
                    if (annotation is TextAnnotation textAnn)
                    {
                        // The Contents property holds the note text
                        notes.Add(textAnn.Contents);
                    }
                }
            }

            // Write each annotation to a new line in the output file
            File.WriteAllLines(outputPath, notes);

            Console.WriteLine($"Text annotations saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
