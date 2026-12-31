// Extract PDF Attachments and Write Their Metadata
//
// Demonstrates how to bind a PDF with PdfExtractor, extract embedded files to a folder, and record
// attachment details such as name, description, MIME type, and size into a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputDir = "Attachments";
        const string metadataFile = "Metadata.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        // ---------------------------------------------------------------------
        // 1. Extract attachments using PdfExtractor (the class that actually writes
        //    the files to disk). PdfExtractor is disposable, so we wrap it in a
        //    using block.
        // ---------------------------------------------------------------------
        using (PdfExtractor extractor = new PdfExtractor())
        {
            extractor.BindPdf(pdfPath);
            extractor.ExtractAttachment(outputDir);
        }

        // ---------------------------------------------------------------------
        // 2. Retrieve attachment metadata. The newer Aspose.Pdf versions expose
        //    attachment information through the Document.EmbeddedFiles collection
        //    rather than through PdfExtractor methods such as GetAttachmentCount
        //    or GetAttachmentInfo (which were removed in recent releases).
        // ---------------------------------------------------------------------
        var pdfDocument = new Document(pdfPath);
        var embeddedFiles = pdfDocument.EmbeddedFiles; // collection of FileSpecification objects

        using (var writer = new StreamWriter(metadataFile, false))
        {
            writer.WriteLine($"Attachment count: {embeddedFiles.Count}");
            writer.WriteLine();

            for (int i = 0; i < embeddedFiles.Count; i++)
            {
                var fileSpec = embeddedFiles[i]; // FileSpecification
                writer.WriteLine($"Attachment #{i + 1}");
                writer.WriteLine($"  Name        : {fileSpec.Name}");
                writer.WriteLine($"  Description : {fileSpec.Description}");
                // MIME type property is named MIMEType (capital "MIME")
                writer.WriteLine($"  MIME Type   : {fileSpec.MIMEType}");
                // Size is available via the Params.Size property; fall back to 0 if Params is null
                long size = fileSpec.Params != null ? fileSpec.Params.Size : 0;
                writer.WriteLine($"  Size (bytes): {size}");
                writer.WriteLine();
            }
        }

        Console.WriteLine($"Attachments extracted to '{outputDir}'.");
        Console.WriteLine($"Metadata written to '{metadataFile}'.");
    }
}
