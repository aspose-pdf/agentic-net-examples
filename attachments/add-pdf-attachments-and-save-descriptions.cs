// Add Attachments to PDF and Export Their Descriptions
//
// The example loads a PDF, embeds two files as attachments with descriptions, saves the modified
// PDF, and then extracts each attachment's description to separate text files.
//
// Aspose.PDF for .NET 26.12.0 example (Attachments), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string sourcePdfPath = "source.pdf";
        const string outputPdfPath = "output_with_attachments.pdf";
        const string attachmentPath1 = "attachment1.docx";
        const string attachmentPath2 = "attachment2.png";
        const string descriptionsDir = "AttachmentDescriptions";

        // Ensure the directory for description files exists
        Directory.CreateDirectory(descriptionsDir);

        // ---------------------------------------------------------------------
        // 1. Ensure the source PDF exists – create a minimal placeholder if missing
        // ---------------------------------------------------------------------
        if (!File.Exists(sourcePdfPath))
        {
            using var placeholder = new Document();
            var page = placeholder.Pages.Add();
            page.Paragraphs.Add(new TextFragment("Placeholder PDF – generated because 'source.pdf' was missing."));
            placeholder.Save(sourcePdfPath);
        }

        // ---------------------------------------------------------------------
        // 2. Ensure the attachment files exist – create simple placeholders when absent
        // ---------------------------------------------------------------------
        EnsureFileExists(attachmentPath1, "This is a placeholder DOCX file.");
        EnsureFileExists(attachmentPath2, string.Empty); // creates a 1×1 PNG if missing

        // ---------------------------------------------------------------------
        // 3. Load the PDF, add the attachments, and save the modified document
        // ---------------------------------------------------------------------
        using var pdfDoc = new Document(sourcePdfPath);

        var fileSpec1 = new FileSpecification(Path.GetFileName(attachmentPath1))
        {
            Description = "First attachment: document file",
            Contents = new MemoryStream(File.ReadAllBytes(attachmentPath1))
        };
        pdfDoc.EmbeddedFiles.Add(fileSpec1);

        var fileSpec2 = new FileSpecification(Path.GetFileName(attachmentPath2))
        {
            Description = "Second attachment: image file",
            Contents = new MemoryStream(File.ReadAllBytes(attachmentPath2))
        };
        pdfDoc.EmbeddedFiles.Add(fileSpec2);

        pdfDoc.Save(outputPdfPath);

        // ---------------------------------------------------------------------
        // 4. Retrieve each attachment's description and write it to a text file
        // ---------------------------------------------------------------------
        int index = 1;
        foreach (FileSpecification attachment in pdfDoc.EmbeddedFiles)
        {
            string description = attachment.Description ?? string.Empty;
            string descriptionFile = Path.Combine(descriptionsDir, $"Attachment_{index}_Description.txt");
            File.WriteAllText(descriptionFile, description);
            index++;
        }

        Console.WriteLine("Attachments added and descriptions saved.");
    }

    /// <summary>
    /// Guarantees that a file exists at <paramref name="path"/>. If the file is missing,
    /// a minimal placeholder appropriate for the file extension is created.
    /// </summary>
    private static void EnsureFileExists(string path, string textContent)
    {
        if (File.Exists(path))
            return;

        string ext = Path.GetExtension(path).ToLowerInvariant();
        if (ext == ".docx")
        {
            // A real DOCX is a zip archive; for the purpose of embedding we can store plain text.
            // Aspose.Pdf treats the byte array as opaque, so a simple text file with a .docx extension works.
            File.WriteAllText(path, textContent);
        }
        else if (ext == ".png")
        {
            // Create a 1×1 pixel transparent PNG (base64‑encoded).
            byte[] pngBytes = Convert.FromBase64String(
                "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+XK6cAAAAASUVORK5CYII=");
            File.WriteAllBytes(path, pngBytes);
        }
        else
        {
            // Fallback – write the supplied text content.
            File.WriteAllText(path, textContent);
        }
    }
}
