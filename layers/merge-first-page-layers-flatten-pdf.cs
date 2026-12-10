// Merge First Page Layers and Flatten PDF
//
// Loads a PDF, merges all optional‑content groups on the first page into a single layer named
// "MergedLayer", then removes all layer operators from every page to flatten the document, and
// finally saves the result.
//
// Aspose.PDF for .NET 26.11.0 example (Layers), compile-tested before publishing.

using System;
using System.IO;
using System.Reflection;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "merged_layers.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // ------------------------------------------------------------
            // 1. Merge all optional‑content groups (layers) on the first page
            //    into a single layer named "MergedLayer".
            //    The high‑level Layer API is not available in the core
            //    Aspose.Pdf namespace, so we manipulate the low‑level
            //    content‑stream operators directly.
            // ------------------------------------------------------------
            const string mergedLayerName = "MergedLayer";
            if (doc.Pages.Count >= 1)
            {
                Page firstPage = doc.Pages[1];
                for (int i = 1; i <= firstPage.Contents.Count; i++)
                {
                    var op = firstPage.Contents[i];
                    // The operator type for the start of an OCG is BeginMarkedContentSequence.
                    // It is not referenced directly (to avoid compile‑time dependency on the
                    // class that may be missing in some versions), so we identify it by name.
                    if (op.GetType().Name == "BeginMarkedContentSequence")
                    {
                        // The operator exposes a writable "Name" property that holds the OCG name.
                        PropertyInfo nameProp = op.GetType().GetProperty("Name", BindingFlags.Public | BindingFlags.Instance);
                        if (nameProp != null && nameProp.CanWrite)
                        {
                            nameProp.SetValue(op, mergedLayerName);
                        }
                    }
                }
            }

            // ------------------------------------------------------------
            // 2. Flatten (remove) all layer operators from every page.
            //    This removes both the begin and end marked‑content operators
            //    ("OC" and "EMC") so the visual content becomes part of the
            //    page’s default content stream.
            // ------------------------------------------------------------
            foreach (Page page in doc.Pages)
            {
                // Iterate backwards because we will be deleting operators.
                for (int i = page.Contents.Count; i >= 1; i--)
                {
                    var op = page.Contents[i];
                    string typeName = op.GetType().Name;
                    if (typeName == "BeginMarkedContentSequence" || typeName == "EndMarkedContentSequence")
                    {
                        page.Contents.Delete(i);
                    }
                }
            }

            // Save the modified PDF. No special SaveOptions are required for a normal PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
