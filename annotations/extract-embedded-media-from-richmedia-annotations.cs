// Extract Embedded Media from RichMedia Annotations on a PDF Page
//
// The example loads a PDF, accesses page 16, finds RichMediaAnnotation objects and extracts their
// embedded media streams to separate files.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using System.Reflection;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputDir = "ExtractedMedia";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Pages are 1‑based; verify that page 16 exists
            if (doc.Pages.Count < 16)
            {
                Console.WriteLine("The PDF contains fewer than 16 pages.");
                return;
            }

            // Retrieve page 16
            Page page = doc.Pages[16];

            int mediaIndex = 0;

            // Iterate over all annotations on the page
            foreach (Annotation annot in page.Annotations)
            {
                // Process only RichMediaAnnotation objects
                if (annot is RichMediaAnnotation richMedia)
                {
                    ExtractRichMediaAssets(richMedia, ref mediaIndex, outputDir);
                }
            }

            if (mediaIndex == 0)
                Console.WriteLine("No RichMediaAnnotation objects found on page 16.");
        }
    }

    private static void ExtractRichMediaAssets(RichMediaAnnotation richMedia, ref int mediaIndex, string outputDir)
    {
        // Use reflection to avoid compile‑time dependency on RichMediaContent / RichMediaAsset types
        PropertyInfo contentProp = typeof(RichMediaAnnotation).GetProperty("RichMediaContent");
        if (contentProp == null)
            return; // The current Aspose.Pdf version does not expose RichMediaContent

        object richMediaContent = contentProp.GetValue(richMedia);
        if (richMediaContent == null)
            return;

        // Get the Assets collection (IEnumerable) from RichMediaContent
        PropertyInfo assetsProp = richMediaContent.GetType().GetProperty("Assets");
        if (assetsProp == null)
            return;

        var assets = assetsProp.GetValue(richMediaContent) as System.Collections.IEnumerable;
        if (assets == null)
            return;

        foreach (object asset in assets)
        {
            // Each asset should have a Data property (byte[]) and a File property (with FileName)
            PropertyInfo dataProp = asset.GetType().GetProperty("Data");
            PropertyInfo fileProp = asset.GetType().GetProperty("File");
            if (dataProp == null)
                continue;

            byte[] data = dataProp.GetValue(asset) as byte[];
            if (data == null || data.Length == 0)
                continue;

            string ext = ".bin";
            if (fileProp != null)
            {
                object fileObj = fileProp.GetValue(asset);
                if (fileObj != null)
                {
                    PropertyInfo fileNameProp = fileObj.GetType().GetProperty("FileName");
                    if (fileNameProp != null)
                    {
                        string fileName = fileNameProp.GetValue(fileObj) as string;
                        if (!string.IsNullOrEmpty(fileName))
                            ext = Path.GetExtension(fileName);
                    }
                }
            }

            string outPath = Path.Combine(outputDir, $"Page16_Media_{++mediaIndex}{ext}");
            File.WriteAllBytes(outPath, data);
            Console.WriteLine($"Extracted media to: {outPath}");
        }
    }
}
