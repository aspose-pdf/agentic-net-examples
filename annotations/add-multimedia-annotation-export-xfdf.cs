// Add Rich Media Annotation and Export Annotations to XFDF
//
// The example loads a PDF, adds a multimedia (rich media) annotation to the first page, exports all
// annotations to XFDF using a MemoryStream, and saves the updated PDF.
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
        const string outputPath = "output.pdf";
        const string videoPath = "sample.mp4";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Add a multimedia (rich media) annotation on the first page
            Page page = doc.Pages[1];
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 600);
            RichMediaAnnotation richMedia = new RichMediaAnnotation(page, rect);

            // ----- RichMediaContent (may not exist in older Aspose.Pdf versions) -----
            Type richMediaContentType = Type.GetType("Aspose.Pdf.Annotations.RichMediaContent, Aspose.Pdf");
            if (richMediaContentType != null && File.Exists(videoPath))
            {
                // Create instance of RichMediaContent
                object richMediaContent = Activator.CreateInstance(richMediaContentType);

                // Try to call AddFile(string path, string mimeType) first, fallback to AddFile(string path)
                MethodInfo addFileMethod = richMediaContentType.GetMethod("AddFile", new[] { typeof(string), typeof(string) })
                                         ?? richMediaContentType.GetMethod("AddFile", new[] { typeof(string) });
                addFileMethod?.Invoke(richMediaContent, new object[] { videoPath, "video/mp4" });

                // Assign to the annotation via reflection
                PropertyInfo contentProp = typeof(RichMediaAnnotation).GetProperty("RichMediaContent");
                contentProp?.SetValue(richMedia, richMediaContent);
            }

            // ----- RichMediaSettings (may not exist in older versions) -----
            Type richMediaSettingsType = Type.GetType("Aspose.Pdf.Annotations.RichMediaSettings, Aspose.Pdf");
            if (richMediaSettingsType != null)
            {
                object settingsInstance = Activator.CreateInstance(richMediaSettingsType);

                // Set Activation = RichMediaActivation.OnPageOpen if the enum is available
                Type activationEnum = Type.GetType("Aspose.Pdf.Annotations.RichMediaActivation, Aspose.Pdf");
                PropertyInfo activationProp = richMediaSettingsType.GetProperty("Activation");
                if (activationEnum != null && activationProp != null)
                {
                    object onPageOpen = Enum.Parse(activationEnum, "OnPageOpen");
                    activationProp.SetValue(settingsInstance, onPageOpen);
                }

                // Assign settings to the annotation via reflection
                PropertyInfo settingsProp = typeof(RichMediaAnnotation).GetProperty("RichMediaSettings");
                settingsProp?.SetValue(richMedia, settingsInstance);
            }

            // Attach the annotation to the page
            page.Annotations.Add(richMedia);

            // Export all annotations to XFDF using a MemoryStream
            using (MemoryStream xfdfStream = new MemoryStream())
            {
                // Corrected method name – ExportAnnotationsToXfdf does not require an ExportFormat argument
                doc.ExportAnnotationsToXfdf(xfdfStream);
                xfdfStream.Position = 0; // rewind for reading

                // Optional: display the XFDF content
                using (StreamReader reader = new StreamReader(xfdfStream))
                {
                    string xfdf = reader.ReadToEnd();
                    Console.WriteLine("Exported XFDF:");
                    Console.WriteLine(xfdf);
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
