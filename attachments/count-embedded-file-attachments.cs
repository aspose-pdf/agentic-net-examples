// Count Embedded File Attachments in a PDF
//
// Loads a PDF, iterates through each page's annotations, and counts how many
// FileAttachmentAnnotation objects are embedded.
//
// Aspose.PDF for .NET 26.12.0 example (Attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            int attachmentCount = 0;

            // Iterate through all pages (1‑based indexing)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Enumerate annotations on the page
                foreach (Annotation annotation in page.Annotations)
                {
                    // Count only FileAttachmentAnnotation objects
                    if (annotation is FileAttachmentAnnotation)
                        attachmentCount++;
                }
            }

            Console.WriteLine($"Total embedded file attachments: {attachmentCount}");
        }
    }
}