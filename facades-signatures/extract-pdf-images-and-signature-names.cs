// Extract PDF Images and List Signature Names into a ZIP
//
// The example binds a PDF to the signature handler, lists all embedded signature names, extracts
// every image from each page, and packages the images into a ZIP archive.
//
// Aspose.PDF for .NET 26.11.0 example (Facades signatures), compile-tested before publishing.

using System;
using System.IO;
using System.IO.Compression;
using System.Collections.Generic;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string zipPath = "images.zip";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // Bind the PDF to the signature handler
        PdfFileSignature pdfSignature = new PdfFileSignature();
        pdfSignature.BindPdf(pdfPath);

        // Retrieve signature names
        IList<Aspose.Pdf.Facades.SignatureName> signatureNames = pdfSignature.GetSignatureNames();
        Console.WriteLine("Signature names found in the document:");
        foreach (Aspose.Pdf.Facades.SignatureName sigName in signatureNames)
        {
            // SignatureName exposes the Name property
            Console.WriteLine($"- {sigName.Name}");
        }

        // Load the PDF document to extract images
        using (Document doc = new Document(pdfPath))
        {
            // Create the ZIP archive that will contain all extracted images
            using (FileStream zipFileStream = new FileStream(zipPath, FileMode.Create))
            using (ZipArchive zip = new ZipArchive(zipFileStream, ZipArchiveMode.Create))
            {
                // Iterate through all pages (Aspose.Pdf uses 1‑based indexing)
                for (int pageIndex = 1; pageIndex <= doc.Pages.Count; pageIndex++)
                {
                    Page page = doc.Pages[pageIndex];

                    // Iterate over each image resource on the page
                    foreach (Aspose.Pdf.XImage img in page.Resources.Images)
                    {
                        // Determine a file name for the image entry
                        // Use the image name if available; otherwise generate a unique name
                        string imageName = !string.IsNullOrEmpty(img.Name)
                            ? img.Name
                            : $"Image_Page{pageIndex}_{Guid.NewGuid():N}";

                        // Ensure the file name has an appropriate extension
                        // XImage may already contain the original format in its Name; if not, default to .bin
                        string entryFileName = imageName;
                        if (!Path.HasExtension(entryFileName))
                            entryFileName += ".bin";

                        // Save the image into a memory stream
                        using (MemoryStream imgStream = new MemoryStream())
                        {
                            // XImage.Save writes the raw image bytes to the stream
                            img.Save(imgStream);
                            imgStream.Position = 0;

                            // Add the image as a new entry in the ZIP archive
                            ZipArchiveEntry entry = zip.CreateEntry(entryFileName);
                            using (Stream entryStream = entry.Open())
                            {
                                imgStream.CopyTo(entryStream);
                            }
                        }
                    }
                }
            }
        }

        Console.WriteLine($"All images have been extracted to '{zipPath}'.");
    }
}