// Create PDF with Multiple Attachments
//
// Shows how to generate a PDF, embed three files each with its own description, and save the
// document to disk.
//
// Aspose.PDF for .NET 26.12.0 example (Attachments), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "output.pdf";

        // Keep the memory streams alive until the document is saved
        var attachmentStreams = new List<MemoryStream>();

        using (Document doc = new Document())
        {
            // Add a simple page with some text
            Page page = doc.Pages.Add();
            page.Paragraphs.Add(new TextFragment("Sample PDF with three attachments"));

            // ----- Attachment 1 -----
            byte[] data1 = Encoding.UTF8.GetBytes("This is the content of attachment 1.");
            MemoryStream ms1 = new MemoryStream(data1);
            attachmentStreams.Add(ms1);
            var fs1 = new FileSpecification("attachment1.txt", "First attachment description");
            fs1.Contents = ms1;
            doc.EmbeddedFiles.Add(fs1);

            // ----- Attachment 2 -----
            byte[] data2 = Encoding.UTF8.GetBytes("Attachment 2 contains different data.");
            MemoryStream ms2 = new MemoryStream(data2);
            attachmentStreams.Add(ms2);
            var fs2 = new FileSpecification("attachment2.txt", "Second attachment description");
            fs2.Contents = ms2;
            doc.EmbeddedFiles.Add(fs2);

            // ----- Attachment 3 -----
            byte[] data3 = Encoding.UTF8.GetBytes("Third attachment payload.");
            MemoryStream ms3 = new MemoryStream(data3);
            attachmentStreams.Add(ms3);
            var fs3 = new FileSpecification("attachment3.txt", "Third attachment description");
            fs3.Contents = ms3;
            doc.EmbeddedFiles.Add(fs3);

            // Save the PDF to disk
            doc.Save(outputPath);
        }

        // Dispose the streams after the document has been saved
        foreach (var ms in attachmentStreams)
        {
            ms.Dispose();
        }

        Console.WriteLine($"PDF created with attachments: {outputPath}");
    }
}
