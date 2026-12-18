// Extract File Attachments from PDF
//
// Shows how to locate FileAttachmentAnnotation objects in a PDF document and save the embedded
// files to a specified folder.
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
        const string outputFolder = "Attachments";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the PDF document inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Aspose.Pdf uses 1‑based page indexing
                for (int i = 1; i <= doc.Pages.Count; i++)
                {
                    Page page = doc.Pages[i];

                    // Iterate over all annotations on the current page
                    foreach (Annotation annot in page.Annotations)
                    {
                        // Identify FileAttachmentAnnotation objects
                        if (annot is FileAttachmentAnnotation fileAnnot)
                        {
                            // The attached file is stored in the File property (FileSpecification)
                            var fileSpec = fileAnnot.File;
                            if (fileSpec != null && fileSpec.Contents != null)
                            {
                                // Use the Name property for the original file name
                                string fileName = fileSpec.Name ?? "attachment.bin";

                                // Resolve name collisions by appending a numeric suffix
                                string destPath = Path.Combine(outputFolder, fileName);
                                int copyIndex = 1;
                                while (File.Exists(destPath))
                                {
                                    string nameOnly = Path.GetFileNameWithoutExtension(fileName);
                                    string ext = Path.GetExtension(fileName);
                                    destPath = Path.Combine(outputFolder, $"{nameOnly}_{copyIndex}{ext}");
                                    copyIndex++;
                                }

                                // Write the embedded file bytes to disk using the Contents stream
                                using (FileStream outStream = File.Create(destPath))
                                {
                                    fileSpec.Contents.CopyTo(outStream);
                                }

                                Console.WriteLine($"Extracted: {destPath} (page {i})");
                            }
                        }
                    }
                }
            }

            Console.WriteLine("All attachments have been extracted.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
