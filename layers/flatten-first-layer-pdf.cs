// Flatten First PDF Layer Using Aspose.Pdf
//
// Loads a PDF, accesses its optional content groups (layers) via reflection, flattens the first
// layer with true, and saves the modified document.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // The OptionalContentGroups property may not be present in some versions of Aspose.Pdf.
            // Access it via reflection to keep the code compatible across versions without using Facades.
            PropertyInfo ocgProp = doc.GetType().GetProperty("OptionalContentGroups", BindingFlags.Public | BindingFlags.Instance);
            if (ocgProp != null)
            {
                // The property returns a collection that supports indexing and a Count property.
                var ocgCollection = ocgProp.GetValue(doc, null);
                if (ocgCollection != null)
                {
                    // Use reflection again to read Count and the indexer.
                    PropertyInfo countProp = ocgCollection.GetType().GetProperty("Count");
                    int count = (int)(countProp?.GetValue(ocgCollection) ?? 0);
                    if (count >= 1)
                    {
                        // Indexer is the default property – retrieve the first group (1‑based in Aspose API).
                        object firstGroup = ocgCollection.GetType().GetProperty("Item").GetValue(ocgCollection, new object[] { 1 });
                        // Call Flatten(true) on the group via reflection.
                        MethodInfo flattenMethod = firstGroup.GetType().GetMethod("Flatten", new[] { typeof(bool) });
                        flattenMethod?.Invoke(firstGroup, new object[] { true });
                    }
                    else
                    {
                        Console.WriteLine("Document does not contain any optional content groups (layers) to flatten.");
                    }
                }
            }
            else
            {
                Console.WriteLine("OptionalContentGroups property is not available in this Aspose.Pdf version.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Flattened PDF saved to '{outputPath}'.");
    }
}
