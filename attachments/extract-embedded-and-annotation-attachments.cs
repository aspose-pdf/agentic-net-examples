// Extract Embedded Files and File Attachment Annotations from PDF
//
// Loads a PDF, extracts both EmbeddedFile streams and files attached via FileAttachmentAnnotations,
// and saves them to a single output folder while handling name collisions.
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
        const string pdfPath   = "input.pdf";
        const string outputDir = "ExtractedAttachments";

        // Verify source PDF exists
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(pdfPath))
            {
                // ---------- Extract EmbeddedFiles ----------
                foreach (FileSpecification fileSpec in doc.EmbeddedFiles)
                {
                    string fileName = fileSpec.Name;
                    string destPath = Path.Combine(outputDir, fileName);

                    // Resolve name collisions by appending a numeric suffix
                    int copyIndex = 1;
                    while (File.Exists(destPath))
                    {
                        string nameOnly = Path.GetFileNameWithoutExtension(fileName);
                        string ext      = Path.GetExtension(fileName);
                        destPath = Path.Combine(outputDir, $"{nameOnly}_{copyIndex}{ext}");
                        copyIndex++;
                    }

                    // Write the embedded file's contents to disk
                    using (FileStream outStream = new FileStream(destPath, FileMode.Create, FileAccess.Write))
                    {
                        if (fileSpec.Contents.CanSeek)
                            fileSpec.Contents.Position = 0;
                        fileSpec.Contents.CopyTo(outStream);
                    }
                }

                // ---------- Extract FileAttachmentAnnotations ----------
                // Pages are 1‑based; iterate accordingly
                for (int i = 1; i <= doc.Pages.Count; i++)
                {
                    Page page = doc.Pages[i];

                    foreach (Annotation annot in page.Annotations)
                    {
                        // Identify FileAttachmentAnnotation instances
                        if (annot is FileAttachmentAnnotation fileAnnot)
                        {
                            FileSpecification fileSpec = fileAnnot.File; // correct property
                            if (fileSpec != null)
                            {
                                string fileName = fileSpec.Name;
                                string destPath = Path.Combine(outputDir, fileName);

                                // Resolve name collisions similarly
                                int copyIndex = 1;
                                while (File.Exists(destPath))
                                {
                                    string nameOnly = Path.GetFileNameWithoutExtension(fileName);
                                    string ext      = Path.GetExtension(fileName);
                                    destPath = Path.Combine(outputDir, $"{nameOnly}_{copyIndex}{ext}");
                                    copyIndex++;
                                }

                                // Write the attached file's contents to disk
                                using (FileStream outStream = new FileStream(destPath, FileMode.Create, FileAccess.Write))
                                {
                                    if (fileSpec.Contents.CanSeek)
                                        fileSpec.Contents.Position = 0;
                                    fileSpec.Contents.CopyTo(outStream);
                                }
                            }
                        }
                    }
                }
            }

            Console.WriteLine($"All attachments extracted to '{outputDir}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
