// Extract PDF File Attachments and Generate a Manifest
//
// The example iterates through all pages of a PDF, extracts each FileAttachmentAnnotation, saves
// the attached files to disk, and creates a JSON manifest that lists the file names and their
// sizes.
//
// Aspose.PDF for .NET 26.12.0 example (Attachments), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputDir = "Attachments";
        const string manifestPath = "manifest.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Ensure the folder for extracted files exists
        Directory.CreateDirectory(outputDir);

        // List that will become the JSON manifest
        var manifest = new List<AttachmentInfo>();

        // Wrap Document in a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Iterate over all annotations on the page
                foreach (Annotation annot in page.Annotations)
                {
                    // Process only FileAttachmentAnnotation objects
                    if (annot is FileAttachmentAnnotation fileAnnot)
                    {
                        // The attached file is stored in the File property
                        var fileSpec = fileAnnot.File;
                        if (fileSpec != null && fileSpec.Contents != null)
                        {
                            // Use only the file name part to avoid path traversal
                            string fileName = Path.GetFileName(fileSpec.Name);
                            string outPath = Path.Combine(outputDir, fileName);

                            // Read the attachment stream into a byte array
                            byte[] fileBytes;
                            using (var ms = new MemoryStream())
                            {
                                fileSpec.Contents.CopyTo(ms);
                                fileBytes = ms.ToArray();
                            }

                            // Write the attached file to disk
                            File.WriteAllBytes(outPath, fileBytes);

                            // Record name and size for the manifest
                            manifest.Add(new AttachmentInfo
                            {
                                FileName = fileName,
                                Size = fileBytes.Length
                            });
                        }
                    }
                }
            }
        }

        // Serialize the manifest to pretty‑printed JSON
        JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(manifest, jsonOptions);
        File.WriteAllText(manifestPath, json);

        Console.WriteLine($"Extracted {manifest.Count} attachment(s). Manifest saved to '{manifestPath}'.");
    }

    // Simple DTO for JSON entries
    private class AttachmentInfo
    {
        public string FileName { get; set; }
        public long Size { get; set; }
    }
}
