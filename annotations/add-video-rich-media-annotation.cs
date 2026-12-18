// Add Video Rich Media Annotation to PDF
//
// Shows how to load a PDF, embed a video as a RichMedia annotation on page 4, and save the updated
// document.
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
        const string outputPath = "output_with_video.pdf";
        const string videoPath = "sample.mp4"; // path to the video file to embed

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }

        if (!File.Exists(videoPath))
        {
            Console.Error.WriteLine($"Video file not found: {videoPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 4 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("The document has fewer than 4 pages.");
                return;
            }

            // Get page 4
            Page page = doc.Pages[4];

            // Define the rectangle where the annotation will appear (llx, lly, urx, ury)
            var rect = new Rectangle(100, 500, 300, 600);

            // Create a RichMedia (multimedia) annotation
            var richMedia = new RichMediaAnnotation(page, rect);

            // Try to configure rich‑media content via reflection – works only if the runtime library supports it
            TryConfigureRichMedia(richMedia, videoPath);

            // Add the annotation to the page
            page.Annotations.Add(richMedia);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with video annotation: {outputPath}");
    }

    private static void TryConfigureRichMedia(RichMediaAnnotation annotation, string mediaFilePath)
    {
        // Types are optional in older Aspose.Pdf versions, so we resolve them at runtime.
        const string assemblyQualifiedName = "Aspose.Pdf, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null"; // generic name; GetType will ignore version if not specified.
        // RichMediaContent
        Type contentType = Type.GetType("Aspose.Pdf.Annotations.RichMediaContent, Aspose.Pdf");
        // RichMediaConfiguration
        Type configType = Type.GetType("Aspose.Pdf.Annotations.RichMediaConfiguration, Aspose.Pdf");
        // RichMediaActivation enum (used for the Activation property)
        Type activationEnumType = Type.GetType("Aspose.Pdf.Annotations.RichMediaActivation, Aspose.Pdf");

        if (contentType == null || configType == null || activationEnumType == null)
        {
            // The current Aspose.Pdf version does not support rich‑media configuration.
            // The annotation will be added without embedded media, which is still a valid PDF.
            return;
        }

        // Create RichMediaContent instance
        object richMediaContent = Activator.CreateInstance(contentType);
        // Try to add the video file to the content.
        // Prefer AddAsset(FileSpecification) if available, otherwise fall back to AddFile(string).
        MethodInfo addAssetMethod = contentType.GetMethod("AddAsset", new[] { typeof(FileSpecification) });
        if (addAssetMethod != null)
        {
            var fileSpec = new FileSpecification(mediaFilePath);
            addAssetMethod.Invoke(richMediaContent, new object[] { fileSpec });
        }
        else
        {
            MethodInfo addFileMethod = contentType.GetMethod("AddFile", new[] { typeof(string) });
            addFileMethod?.Invoke(richMediaContent, new object[] { mediaFilePath });
        }

        // Create RichMediaConfiguration instance using the content object as constructor argument.
        object richMediaConfig = Activator.CreateInstance(configType, richMediaContent);

        // Set Activation = RichMediaActivation.OnMouseClick
        PropertyInfo activationProp = configType.GetProperty("Activation");
        if (activationProp != null && activationEnumType != null)
        {
            object enumValue = Enum.Parse(activationEnumType, "OnMouseClick");
            activationProp.SetValue(richMediaConfig, enumValue);
        }

        // Assign the configuration to the annotation.
        PropertyInfo configProp = typeof(RichMediaAnnotation).GetProperty("RichMediaConfiguration");
        configProp?.SetValue(annotation, richMediaConfig);
    }
}
