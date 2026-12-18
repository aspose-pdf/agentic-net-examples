// Add Embedded File Attachments to PDF from Streams
//
// Demonstrates loading a PDF, embedding three files from in‑memory streams as attachments, saving
// the updated PDF, and writing the attachment names to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string attachmentListPath = "attachments.txt";

        // Verify the source PDF exists
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        // Create three in‑memory streams that will be used as attachment contents.
        // They are kept alive until after the document is saved.
        var streams = new[]
        {
            CreateStream("Content of attachment 1"),
            CreateStream("Content of attachment 2"),
            CreateStream("Content of attachment 3")
        };

        // Load the PDF and embed the streams as files.
        using (Document doc = new Document(inputPdfPath))
        {
            doc.EmbeddedFiles.Add(CreateFileSpec("AttachmentOne.txt", streams[0]));
            doc.EmbeddedFiles.Add(CreateFileSpec("AttachmentTwo.txt", streams[1]));
            doc.EmbeddedFiles.Add(CreateFileSpec("AttachmentThree.txt", streams[2]));

            // Save the modified PDF.
            doc.Save(outputPdfPath);
        }

        // Dispose the temporary streams now that the PDF has been written.
        foreach (var s in streams) s.Dispose();

        // Write the list of attachment names to a text file.
        string[] attachmentNames = { "AttachmentOne.txt", "AttachmentTwo.txt", "AttachmentThree.txt" };
        File.WriteAllLines(attachmentListPath, attachmentNames);

        Console.WriteLine($"PDF saved to '{outputPdfPath}'. Attachment list written to '{attachmentListPath}'.");
    }

    // Helper: creates a MemoryStream containing the supplied text.
    private static MemoryStream CreateStream(string text)
    {
        var ms = new MemoryStream();
        using (var writer = new StreamWriter(ms, leaveOpen: true))
        {
            writer.Write(text);
            writer.Flush();
        }
        ms.Position = 0;
        return ms;
    }

    // Helper: builds a FileSpecification whose Contents are supplied via a Stream.
    private static FileSpecification CreateFileSpec(string name, Stream content)
    {
        var spec = new FileSpecification(name);
        spec.Contents = content;
        return spec;
    }
}
