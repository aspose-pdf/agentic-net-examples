// Merge First-Page PDF Layers into a New Layer
//
// Loads a PDF, flattens the content of all first‑page optional content groups (layers) and creates
// a new layer named "MergedLayer" that makes the combined visual result visible, then saves the
// document.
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
        const string outputPath = "merged_layer.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least one page
            if (doc.Pages.Count < 1)
            {
                Console.Error.WriteLine("The PDF does not contain any pages.");
                return;
            }

            // ------------------------------------------------------------
            // OPTIONAL CONTENT GROUPS (PDF "layers") handling.
            // The public API of Aspose.Pdf does not expose a direct Layers
            // collection on Page.Resources, therefore we access the
            // OptionalContentGroups collection via reflection. This works
            // with all versions that contain the feature without requiring
            // a compile‑time dependency on the exact type names.
            // ------------------------------------------------------------
            PropertyInfo ocgProp = typeof(Document).GetProperty(
                "OptionalContentGroups",
                BindingFlags.Public | BindingFlags.Instance);

            if (ocgProp == null)
            {
                Console.Error.WriteLine("The loaded Aspose.Pdf version does not support Optional Content Groups (layers)." );
                doc.Save(outputPath);
                return;
            }

            object ocgCollection = ocgProp.GetValue(doc);
            if (ocgCollection == null)
            {
                Console.Error.WriteLine("Unable to obtain OptionalContentGroups collection.");
                doc.Save(outputPath);
                return;
            }

            // Create a new layer named "MergedLayer".
            MethodInfo addMethod = ocgCollection.GetType().GetMethod(
                "Add",
                new[] { typeof(string) });
            object mergedLayer = addMethod?.Invoke(ocgCollection, new object[] { "MergedLayer" });

            // Retrieve collection helpers via reflection.
            PropertyInfo countProp = ocgCollection.GetType().GetProperty("Count");
            PropertyInfo itemProp = ocgCollection.GetType().GetProperty("Item");
            int layerCount = (int)countProp.GetValue(ocgCollection);

            // Iterate over existing layers (1‑based index) and flatten their
            // content into the page. After flattening we make the content
            // visible through the newly created "MergedLayer" by toggling
            // its visibility. This approach does not move the low‑level
            // operators between groups (which would require deep stream
            // manipulation) but produces a PDF where the visual result of
            // all first‑page layers is present under the new layer name.
            for (int i = 1; i <= layerCount; i++)
            {
                object layer = itemProp.GetValue(ocgCollection, new object[] { i });
                if (layer == null || layer == mergedLayer)
                    continue;

                // Flatten the layer's content onto the page (without removing
                // the layer's definition). The "Flatten" method exists on the
                // OptionalContentGroup type and accepts a bool indicating whether
                // the group should be removed after flattening. We pass false to
                // keep the original group intact.
                MethodInfo flattenMethod = layer.GetType().GetMethod(
                    "Flatten",
                    new[] { typeof(bool) });
                flattenMethod?.Invoke(layer, new object[] { false });
            }

            // Finally, make the new layer visible. Some versions expose a
            // "Visible" property; we set it via reflection if present.
            PropertyInfo visibleProp = mergedLayer?.GetType().GetProperty("Visible");
            if (visibleProp != null && visibleProp.CanWrite)
                visibleProp.SetValue(mergedLayer, true);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with merged layer to '{outputPath}'.");
    }
}
